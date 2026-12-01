using Avalonia.Threading;
using Lightflow.Application;
using LightflowStudio;

namespace Lightflow.UI;

public enum BrowserChildFolderState { Unknown, Unavailable, Empty, Present }

public sealed partial class BrowserViewModel
{
    private BrowserLocationMonitor? _folderMonitor;
    private CancellationTokenSource? _folderObservation;

    public BrowserChildFolderState ChildFolders { get; private set; } = BrowserChildFolderState.Unknown;

    private static BrowserChildFolderState FolderState(MediaFolderEnumerationStatus status, int count) =>
        status != MediaFolderEnumerationStatus.Succeeded ? BrowserChildFolderState.Unavailable :
        count == 0 ? BrowserChildFolderState.Empty : BrowserChildFolderState.Present;

    private void ObserveCurrentFolder()
    {
        if (_folderMonitor is not null ||
            ChildFolders is BrowserChildFolderState.Unknown or BrowserChildFolderState.Unavailable ||
            locations is not IBrowserChildFolderHints hints || Location?.AbsolutePath is not { } path) return;

        // Network notifications are not reliable across SMB servers. Activation and volume
        // reconciliation provide bounded opportunities to recheck with the existing native adapter.
        var mount = Roots.Where(root => root.Section is BrowserLocationSection.Devices or BrowserLocationSection.Network &&
                root.AbsolutePath is { } absolute && Under(path, absolute))
            .OrderByDescending(root => root.AbsolutePath!.Length).FirstOrDefault();
        if (mount?.Section != BrowserLocationSection.Devices ||
            (mount.AbsolutePath == "/" && Under(path, "/Volumes")) ||
            hints.WatchChildFolders(path) is not { } source) return;
        var generation = _generation;
        _folderMonitor = new BrowserLocationMonitor(source, async token =>
        {
            await Dispatcher.UIThread.InvokeAsync(() =>
                generation == _generation ? ReconcileCurrentFolderAsync(token) : Task.CompletedTask);
        });
        // A change between enumeration and hint registration must not be lost.
        _folderMonitor.RequestUpdate();
    }

    private void StopFolderObservations()
    {
        _folderObservation?.Cancel();
        _folderObservation = null;
        var monitor = _folderMonitor;
        _folderMonitor = null;
        if (monitor is not null) _ = monitor.DisposeAsync();
    }

    public Task ReconcileUnwatchedFolderAsync() =>
        _folderMonitor is null ? ReconcileCurrentFolderAsync() : Task.CompletedTask;

    private async Task ReconcileCurrentFolderAsync(CancellationToken cancellationToken = default)
    {
        if (IsLoading || locations is null || Location?.AbsolutePath is not { } path || IsKnownUnmountedPath(path)) return;
        _folderObservation?.Cancel();
        using var request = CancellationTokenSource.CreateLinkedTokenSource(_lifetime.Token, cancellationToken);
        _folderObservation = request;
        request.CancelAfter(TimeSpan.FromSeconds(2));
        var generation = _generation;
        var state = BrowserChildFolderState.Unavailable;
        try
        {
            var listing = await locations.GetFoldersAsync(path, request.Token).WaitAsync(request.Token);
            state = FolderState(listing.Status, listing.Folders.Count);
        }
        catch (OperationCanceledException) when (request.IsCancellationRequested) { }
        catch (Exception error) { Console.Error.WriteLine($"Child folder check failed: {error}"); }
        finally
        {
            if (ReferenceEquals(_folderObservation, request))
            {
                _folderObservation = null;
                if (generation == _generation && !cancellationToken.IsCancellationRequested && ChildFolders != state)
                {
                    ChildFolders = state;
                    ObserveCurrentFolder();
                    Notify();
                }
            }
        }
    }
}
