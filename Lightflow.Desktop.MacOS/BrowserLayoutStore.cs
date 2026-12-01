using System.Text.Json;
using System.Text.Json.Nodes;
using LightflowStudio;
using Lightflow.UI;

namespace Lightflow.Desktop.MacOS;

// Optional presentation preferences in the explicit isolated profile, never in the Catalog.
// Presentation and an optional Catalog-bound location bookmark only; no media records, selection or schema.
internal static class BrowserLayoutStore
{
    public static BrowserLayout Load(string root)
    {
        try
        {
            var json=File.ReadAllText(Path.Combine(root,"browser-layout.json"));
            using var document=JsonDocument.Parse(json);
            // Migrate the initial draft's ratios against its 1280-point reference window.
            if(document.RootElement.TryGetProperty("Navigation",out var navigation))
            {
                var left=navigation.GetDouble(); var right=document.RootElement.GetProperty("Right").GetDouble();
                var center=document.RootElement.GetProperty("Assets").GetDouble();
                if(!double.IsFinite(left+right+center) || left<=0 || right<=0 || center<=0 || Math.Abs(left+right+center-1)>.01) return new();
                return new BrowserLayout(left*1236,right*1236,document.RootElement.GetProperty("RightOpen").GetBoolean()).Validated();
            }
            // These preferences are numeric enums. Ignore malformed values without losing the rest of the layout.
            var preferences = JsonNode.Parse(json)!.AsObject();
            foreach (var key in new[] { nameof(BrowserLayout.ThumbnailSize), nameof(BrowserLayout.CardMode) })
                if (preferences.TryGetPropertyValue(key, out var value) &&
                    (value is not JsonValue number || !number.TryGetValue<int>(out _)))
                    preferences.Remove(key);
            var layout = (preferences.Deserialize<BrowserLayout>() ?? new()).Validated();
            if (!document.RootElement.TryGetProperty("QueryContinuation", out var saved) || saved.ValueKind == JsonValueKind.Null)
                return layout;
            try
            {
                var continuation = saved.Deserialize<BrowserQueryBookmark>();
                if (continuation is not { Version: 1, Location: { } bookmark, Query: { } query } ||
                    bookmark != layout.LastLocation || bookmark.CatalogId == Guid.Empty || bookmark.RootId == Guid.Empty ||
                    bookmark.RelativeFolder is null)
                    return layout with { QueryRecovery = "Saved query preferences were reset." };
                var normalized = NormalizeQuery(query);
                return layout with
                {
                    QueryContinuation = continuation with { Query = normalized },
                    QueryRecovery = normalized == query ? null : "Some saved query settings were reset."
                };
            }
            catch (Exception error) when (error is JsonException or InvalidOperationException or ArgumentException)
            { return layout with { QueryRecovery = "Saved query preferences were reset." }; }
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or JsonException or InvalidOperationException or KeyNotFoundException or FormatException) { return new(); }
    }
    private static BrowserQuery NormalizeQuery(BrowserQuery query)
    {
        var filters = (query.Filters ?? []).Where(ValidPredicate).Distinct().ToArray();
        var search = query.SearchText is { Length: <= 4096 } ? query.SearchText : "";
        var validSort = Enum.IsDefined(query.SortMode) && query.SortMode is not
            (BrowserSortMode.Manual or BrowserSortMode.CaptureDate or BrowserSortMode.FrameRate);
        if (validSort && query.MatchMode == BrowserMatchMode.All && search == query.SearchText &&
            query.Filters?.SequenceEqual(filters) == true) return query;
        return query with { SearchText = search, Filters = filters, MatchMode = BrowserMatchMode.All,
            SortMode = validSort ? query.SortMode : BrowserSortMode.Name,
            SortDescending = validSort && query.SortDescending };
    }

    private static bool ValidPredicate(BrowserFilterPredicate predicate) => predicate is not null &&
        Enum.IsDefined(predicate.Comparison) && predicate.Field switch
        {
            BrowserFilterField.MediaType => predicate.MediaTypeValue is { } type && BrowserQueryEngine.PresentableCategories.Contains(type),
            BrowserFilterField.Duration => predicate.NumberValue is > 0 and <= 315537897599 &&
                predicate.Comparison is BrowserNumberComparison.GreaterThanOrEqual or BrowserNumberComparison.LessThanOrEqual,
            BrowserFilterField.Resolution => PixelCount(predicate.NumberValue) && PixelCount(predicate.NumberValue2),
            BrowserFilterField.Rating => predicate.NumberValue is >= 1 and <= 5 && predicate.NumberValue == Math.Truncate(predicate.NumberValue.Value),
            BrowserFilterField.Flag => BrowserClassificationFilterChoices.Flags.Contains(predicate),
            BrowserFilterField.ColorLabel => BrowserClassificationFilterChoices.ColorLabels.Contains(predicate),
            BrowserFilterField.Keyword => predicate.TextValue is { Length: > 0 and <= 4096 },
            BrowserFilterField.ColorState or BrowserFilterField.ReviewRangeState or BrowserFilterField.SubclipState => predicate.BooleanValue is not null,
            BrowserFilterField.CameraLutState or BrowserFilterField.CreativeLutState => predicate.BooleanValue == true,
            _ => false
        };

    private static bool PixelCount(double? value) => value is > 0 and <= int.MaxValue && value == Math.Truncate(value.Value);

    public static void Save(string root, BrowserLayout layout)
    {
        var temporary=Path.Combine(root,$"browser-layout.{Guid.NewGuid():N}.tmp");
        try
        {
            Directory.CreateDirectory(root);
            var document = JsonSerializer.SerializeToNode(layout.Validated())!.AsObject();
            if (layout.QueryContinuation is { } query)
                document["QueryContinuation"] = JsonSerializer.SerializeToNode(query);
            File.WriteAllText(temporary, document.ToJsonString());
            File.Move(temporary,Path.Combine(root,"browser-layout.json"),overwrite:true);
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        { Console.Error.WriteLine($"Browser layout preferences could not be saved: {error.Message}"); }
        finally { try { File.Delete(temporary); } catch (Exception error) when (error is IOException or UnauthorizedAccessException) { } }
    }
}
