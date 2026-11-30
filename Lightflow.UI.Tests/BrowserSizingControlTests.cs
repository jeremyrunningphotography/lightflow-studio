using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Shapes;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using LightflowStudio;
using Xunit;

namespace Lightflow.UI.Tests;

public sealed partial class BrowserTests
{
    [AvaloniaFact]
    public async Task BrowserSizingControlAlignsItsStopsAndRetainsNativeInteraction()
    {
        var shell = new ShellViewModel(new FakeShellBrowser(), new FakeLocations());
        var window = new ShellWindow(shell);
        window.Show();
        try
        {
            await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);
            window.UpdateLayout();
            var pane = window.Browser!;
            var slider = window.GetVisualDescendants().OfType<Slider>().Single();
            var controls = Assert.IsType<StackPanel>(slider.Parent);
            var smaller = Assert.IsType<Button>(controls.Children[1]);
            var larger = Assert.IsType<Button>(controls.Children[3]);
            Assert.Equal(9, Assert.IsType<Avalonia.Controls.Shapes.Path>(smaller.Content).Width);
            Assert.Equal(15, Assert.IsType<Avalonia.Controls.Shapes.Path>(larger.Content).Width);
            var frame = window.GetVisualDescendants().OfType<Border>().Single(b =>
                AutomationProperties.GetAutomationId(b) == "ShellStatusRegion");
            var sizeTrack = slider.GetVisualDescendants().OfType<Border>().Single(b => b.Name == "SizeTrack");
            var focus = slider.GetVisualDescendants().OfType<Border>().Single(b => b.Name == "SizeFocus");
            var thumb = slider.GetVisualDescendants().OfType<Thumb>().Single();
            var knob = thumb.GetVisualDescendants().OfType<Ellipse>().Single();
            var dots = slider.GetVisualDescendants().OfType<Ellipse>().Where(e => e.Name != "Knob").ToArray();
            var modes = window.GetVisualDescendants().OfType<ToggleButton>().Where(b => b.Classes.Contains("lf-grid-mode"))
                .Where(b => b.GetVisualAncestors().Contains(pane.StatusView)).ToArray();
            Assert.Equal(3, modes.Length);
            Assert.Equal(6, dots.Length);

            Point Center(Control control, Visual relative) => control.TranslatePoint(control.Bounds.Center - control.Bounds.Position, relative)!.Value;
            void Click(Control control)
            {
                var p = Center(control, window);
                window.MouseMove(p);
                if (control is Button hovered)
                    Assert.Equal(Color.Parse("#1D2129"), Assert.IsAssignableFrom<ISolidColorBrush>(hovered.Background).Color);
                window.MouseDown(p, MouseButton.Left);
                if (control is Button pressed)
                    Assert.Equal(Color.Parse("#282129"), Assert.IsAssignableFrom<ISolidColorBrush>(pressed.Background).Color);
                window.MouseUp(p, MouseButton.Left);
                window.UpdateLayout();
            }

            foreach (var width in new[] { 1440d, 1120d })
            {
                window.Width = width;
                await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);
                window.UpdateLayout();
                Assert.Equal(width, window.Bounds.Width);
                foreach (var mode in Enum.GetValues<BrowserLayoutMode>())
                {
                    pane.SetPresentation(mode);
                    foreach (var level in BrowserThumbnailSizing.Levels)
                    {
                        slider.Value = (int)level;
                        window.UpdateLayout();
                        Assert.Equal(level, pane.ThumbnailSize);
                        Assert.Equal(new Size(64, 20), slider.Bounds.Size);
                        Assert.Equal(new Size(11, 11), knob.Bounds.Size);
                        Assert.Equal(20, thumb.Bounds.Height);
                        Assert.Equal(3, sizeTrack.Bounds.Height);
                        var knobCenter = Center(knob, frame);
                        var dotCenter = Center(dots[(int)level], frame);
                        Assert.InRange(Math.Abs(knobCenter.X - dotCenter.X), 0, 1);
                        Assert.InRange(Math.Abs(knobCenter.Y - Center(sizeTrack, frame).Y), 0, 1);
                        Assert.InRange(Math.Abs(knobCenter.Y - Center(modes[0], frame).Y), 0, 1);
                        Assert.InRange(knobCenter.Y, 5.5, frame.Bounds.Height - 5.5);
                        Assert.Equal(34, frame.Bounds.Height);
                        Assert.Equal(level != BrowserThumbnailSize.Small, smaller.IsEnabled);
                        Assert.Equal(level != BrowserThumbnailSize.Maximum, larger.IsEnabled);
                        Assert.All(modes, button => Assert.Equal(mode == BrowserLayoutMode.Grid, button.IsEnabled));
                    }
                }
            }

            slider.Value = 0;
            window.UpdateLayout();
            var hover = Center(knob, window);
            window.MouseMove(new Point(30, 30));
            window.MouseMove(hover);
            Dispatcher.UIThread.RunJobs();
            Assert.True(thumb.IsPointerOver, $"hover={hover}, slider visible={slider.IsEffectivelyVisible}, hit={window.InputHitTest(hover)}");
            Assert.Equal(Color.Parse("#F5F7FA"), Assert.IsAssignableFrom<ISolidColorBrush>(knob.Fill).Color);
            var start = Center(knob, window);
            window.MouseDown(start, MouseButton.Left);
            Assert.Equal(Color.Parse("#FF9A66"), Assert.IsAssignableFrom<ISolidColorBrush>(knob.Fill).Color);
            var end = Center(dots[5], window);
            window.MouseMove(end, RawInputModifiers.LeftMouseButton);
            window.MouseUp(end, MouseButton.Left);
            window.UpdateLayout();
            Assert.Equal(BrowserThumbnailSize.Maximum, pane.ThumbnailSize);

            Click(dots[2]);
            Assert.Equal(BrowserThumbnailSize.Large, pane.ThumbnailSize);
            Click(smaller);
            Assert.Equal(BrowserThumbnailSize.Medium, pane.ThumbnailSize);
            Click(larger);
            Assert.Equal(BrowserThumbnailSize.Large, pane.ThumbnailSize);
            slider.Focus(NavigationMethod.Tab);
            Assert.True(slider.IsFocused);
            Assert.Equal(Color.Parse("#FF9A66"), Assert.IsAssignableFrom<ISolidColorBrush>(focus.BorderBrush).Color);
            window.KeyPressQwerty(PhysicalKey.ArrowRight, 0);
            window.KeyReleaseQwerty(PhysicalKey.ArrowRight, 0);
            Assert.Equal(BrowserThumbnailSize.ExtraLarge, pane.ThumbnailSize);

            if (Environment.GetEnvironmentVariable("LIGHTFLOW_UI_EVIDENCE") is { } directory)
            {
                pane.SetPresentation(BrowserLayoutMode.Grid);
                window.MouseMove(new Point(20, 80));
                modes[0].Focus(NavigationMethod.Unspecified);
                foreach (var level in BrowserThumbnailSizing.Levels)
                {
                    slider.Value = (int)level;
                    window.UpdateLayout();
                    AvaloniaHeadlessPlatform.ForceRenderTimerTick();
                    window.CaptureRenderedFrame()!.Save(System.IO.Path.Combine(directory, $"i03-{level}.png"));
                }
            }
        }
        finally
        {
            window.Close();
            await shell.CloseAsync();
        }
    }
}
