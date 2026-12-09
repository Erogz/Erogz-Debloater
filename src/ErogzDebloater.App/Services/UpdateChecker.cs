using System.Net.Http;
using System.Text.Json;

namespace ErogzDebloater.App.Services;

public sealed record UpdateInfo(string Version, string Url);

/// <summary>One request per day to the public GitHub API. Silent on any failure.</summary>
public static class UpdateChecker
{
    private const string LatestRelease = "https://api.github.com/repos/Erogz/Erogz-Debloater/releases/latest";

    /// <summary>Stable asset name, so the URL does not change between releases.</summary>
    public const string DownloadUrl = "https://github.com/Erogz/Erogz-Debloater/releases/latest/download/ErogzDebloater-win-x64.zip";

    public static async Task<UpdateInfo?> CheckAsync(CancellationToken ct = default)
    {
        var settings = AppSettings.Current;
        var current = typeof(UpdateChecker).Assembly.GetName().Version ?? new Version(1, 0, 0);

        if (DateTimeOffset.UtcNow - settings.LastUpdateCheck < TimeSpan.FromHours(24) &&
            settings.LatestVersion is { Length: > 0 } cached)
        {
            return Compare(cached, settings.LatestUrl, current);
        }

        try
        {
            using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(6) };
            http.DefaultRequestHeaders.UserAgent.ParseAdd("ErogzDebloater");

            var json = await http.GetStringAsync(LatestRelease, ct).ConfigureAwait(false);
            using var document = JsonDocument.Parse(json);
            var tag = document.RootElement.GetProperty("tag_name").GetString()?.TrimStart('v', 'V');
            var url = document.RootElement.GetProperty("html_url").GetString();

            if (tag is null || url is null)
            {
                return null;
            }

            settings.LatestVersion = tag;
            settings.LatestUrl = url;
            settings.LastUpdateCheck = DateTimeOffset.UtcNow;
            settings.Save();

            return Compare(tag, url, current);
        }
        catch (Exception)
        {
            return null;
        }
    }

    private static UpdateInfo? Compare(string? tag, string? url, Version current)
    {
        if (tag is null || url is null || !Version.TryParse(tag, out var latest))
        {
            return null;
        }

        var installed = new Version(current.Major, current.Minor, Math.Max(current.Build, 0));
        var available = new Version(latest.Major, latest.Minor, Math.Max(latest.Build, 0));
        return available > installed ? new UpdateInfo(available.ToString(3), url) : null;
    }
}
