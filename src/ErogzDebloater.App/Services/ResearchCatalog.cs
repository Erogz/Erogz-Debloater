using System.Text.Json;

namespace ErogzDebloater.App.Services;

public sealed record ResearchEntry(string Source, DateOnly Verified, string Measurement);

/// <summary>
/// Reads <c>research.json</c> from the app folder. Every tweak carries a source
/// and the date its mechanism was last checked; the release gate in
/// <c>tools/check_research.py</c> fails when one is missing.
/// </summary>
public static class ResearchCatalog
{
    private static readonly Lazy<Dictionary<string, ResearchEntry>> Cached = new(Load);

    public static ResearchEntry? Find(string id) =>
        Cached.Value.TryGetValue(id, out var entry) ? entry : null;

    private static Dictionary<string, ResearchEntry> Load()
    {
        var entries = new Dictionary<string, ResearchEntry>(StringComparer.OrdinalIgnoreCase);
        try
        {
            var path = Path.Combine(AppContext.BaseDirectory, "research.json");
            if (!File.Exists(path))
            {
                return entries;
            }

            using var document = JsonDocument.Parse(File.ReadAllText(path));
            if (!document.RootElement.TryGetProperty("entries", out var map))
            {
                return entries;
            }

            foreach (var property in map.EnumerateObject())
            {
                var source = property.Value.TryGetProperty("source", out var s) ? s.GetString() ?? "" : "";
                var verifiedRaw = property.Value.TryGetProperty("verified", out var v) ? v.GetString() ?? "" : "";
                var measurement = property.Value.TryGetProperty("measurement", out var m) ? m.GetString() ?? "" : "";

                if (source.Length == 0 || !DateOnly.TryParse(verifiedRaw, out var verified))
                {
                    continue;
                }

                entries[property.Name] = new ResearchEntry(source, verified, measurement);
            }
        }
        catch (Exception)
        {
            // Research metadata is guidance; never block the app on it.
        }

        return entries;
    }
}
