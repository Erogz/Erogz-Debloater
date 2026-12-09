using ErogzDebloater.Core;

namespace ErogzDebloater.Core.Tests;

internal sealed class FakeRegistry : IRegistryProvider
{
    public Dictionary<string, (string Kind, string Data)> Values { get; } = new(StringComparer.OrdinalIgnoreCase);

    public RegValue Read(string hive, string path, string? name)
    {
        var key = Key(hive, path, name);
        return Values.TryGetValue(key, out var value) ? new RegValue(true, value.Kind, value.Data) : RegValue.Missing;
    }

    public void Write(string hive, string path, string? name, string kind, string data) =>
        Values[Key(hive, path, name)] = (kind, data);

    public void DeleteValue(string hive, string path, string? name) => Values.Remove(Key(hive, path, name));

    private static string Key(string hive, string path, string? name) => $"{hive}\\{path}\\{name ?? ""}";
}

internal sealed class FakeRunner : IProcessRunner
{
    public List<(string FileName, string[] Arguments)> Calls { get; } = [];

    public Task<ProcessResult> RunAsync(string fileName, IEnumerable<string> arguments, CancellationToken ct)
    {
        Calls.Add((fileName, arguments.ToArray()));
        return Task.FromResult(new ProcessResult(0, "", ""));
    }
}

internal static class TestEnvironment
{
    public static TweakEngine CreateEngine(FakeRegistry registry, FakeRunner? runner = null, string? journalRoot = null)
    {
        runner ??= new FakeRunner();
        var catalog = TweakCatalog.LoadDefault();
        var journals = new JournalStore(journalRoot ?? Path.Combine(Path.GetTempPath(), "erogz-tests", Guid.NewGuid().ToString("N")));
        return new TweakEngine(catalog, registry, runner, new AppxService(runner), new BackupService(runner), journals);
    }
}

public sealed class CatalogTests
{
    [Fact]
    public void CatalogLoadsAndIsNotEmpty()
    {
        var catalog = TweakCatalog.LoadDefault();
        Assert.True(catalog.Tweaks.Count >= 50);
        Assert.All(catalog.Tweaks, t => Assert.False(string.IsNullOrWhiteSpace(t.Name)));
        Assert.All(catalog.Tweaks, t => Assert.NotEmpty(t.Actions));
    }

    [Fact]
    public void EveryTweakIdIsUniqueAndLowercase()
    {
        var catalog = TweakCatalog.LoadDefault();
        Assert.Equal(catalog.Tweaks.Count, catalog.Tweaks.Select(t => t.Id).Distinct(StringComparer.Ordinal).Count());
        Assert.All(catalog.Tweaks, t => Assert.Equal(t.Id.ToLowerInvariant(), t.Id));
    }

    [Fact]
    public void CommandTweaksDeclareADetectProbe()
    {
        var catalog = TweakCatalog.LoadDefault();
        Assert.All(
            catalog.Tweaks.Where(t => t.Actions.Any(a => a.Type.Equals("command", StringComparison.OrdinalIgnoreCase))),
            t => Assert.NotNull(t.Detect));
    }
}

public sealed class EngineTests
{
    [Fact]
    public async Task ApplyThenRevertRestoresPreviousRegistryValue()
    {
        var registry = new FakeRegistry();
        const string path = "SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Explorer\\Advanced";
        registry.Write("HKCU", path, "HideFileExt", "DWord", "1");

        var engine = TestEnvironment.CreateEngine(registry);
        var tweak = engine.Tweaks.Single(t => t.Id == "explorer.file-extensions");

        Assert.Equal(TweakState.NotApplied, await engine.DetectAsync(tweak, default));

        var applied = await engine.ApplyAsync([tweak], new ApplyOptions { CreateRestorePoint = false }, null, default);
        Assert.Equal(1, applied.AppliedActions);
        Assert.Equal(0, applied.FailedActions);
        Assert.NotNull(applied.JournalPath);
        Assert.Equal(TweakState.Applied, await engine.DetectAsync(tweak, default));

        var reverted = await engine.RevertAsync(applied.JournalPath!, null, default);
        Assert.Equal(1, reverted.RevertedActions);
        Assert.Equal("1", registry.Read("HKCU", path, "HideFileExt").Data);
    }

    [Fact]
    public async Task RevertDeletesValueThatDidNotExistBefore()
    {
        var registry = new FakeRegistry();
        var engine = TestEnvironment.CreateEngine(registry);
        var tweak = engine.Tweaks.Single(t => t.Id == "privacy.advertising-id");

        var applied = await engine.ApplyAsync([tweak], new ApplyOptions { CreateRestorePoint = false }, null, default);
        await engine.RevertAsync(applied.JournalPath!, null, default);

        Assert.Empty(registry.Values);
    }

    [Fact]
    public async Task PlanIsReadOnly()
    {
        var registry = new FakeRegistry();
        var engine = TestEnvironment.CreateEngine(registry);
        var tweak = engine.Tweaks.Single(t => t.Id == "explorer.taskbar-align-left");

        var plan = await engine.PlanAsync([tweak], default);

        Assert.Single(plan);
        Assert.Empty(registry.Values);
        Assert.Contains("TaskbarAl", plan[0].Change);
    }

    [Fact]
    public async Task DetectionIsIdempotentForServiceTweaks()
    {
        var registry = new FakeRegistry();
        registry.Write("HKLM", @"SYSTEM\CurrentControlSet\Services\DiagTrack", "Start", "DWord", "2");
        var engine = TestEnvironment.CreateEngine(registry);
        var tweak = engine.Tweaks.Single(t => t.Id == "privacy.diagtrack-service");

        Assert.Equal(TweakState.NotApplied, await engine.DetectAsync(tweak, default));
        await engine.ApplyAsync([tweak], new ApplyOptions { CreateRestorePoint = false }, null, default);
        Assert.Equal(TweakState.Applied, await engine.DetectAsync(tweak, default));
    }

    [Fact]
    public async Task CommandTweakUsesItsDetectProbe()
    {
        var registry = new FakeRegistry();
        var engine = TestEnvironment.CreateEngine(registry);
        var tweak = engine.Tweaks.Single(t => t.Id == "system.hibernation");

        Assert.Equal(TweakState.NotApplied, await engine.DetectAsync(tweak, default));

        registry.Write("HKLM", @"SYSTEM\CurrentControlSet\Control\Power", "HibernateEnabled", "DWord", "0");
        Assert.Equal(TweakState.Applied, await engine.DetectAsync(tweak, default));
    }

    [Fact]
    public async Task DefaultUpdateProfileRemovesAndRestoresPolicies()
    {
        const string policyPath = "SOFTWARE\\Policies\\Microsoft\\Windows\\WindowsUpdate";
        const string servicePath = "SYSTEM\\CurrentControlSet\\Services\\BITS";
        var registry = new FakeRegistry();
        registry.Write("HKLM", policyPath, "DeferFeatureUpdates", "DWord", "0");
        registry.Write("HKLM", servicePath, "Start", "DWord", "4");

        var engine = TestEnvironment.CreateEngine(registry);
        var defaults = engine.Tweaks.Single(t => t.Id == "updates.default");

        var applied = await engine.ApplyAsync([defaults], new ApplyOptions { CreateRestorePoint = false }, null, default);
        Assert.Equal(0, applied.FailedActions);
        Assert.False(registry.Read("HKLM", policyPath, "DeferFeatureUpdates").Exists);
        Assert.Equal("2", registry.Read("HKLM", servicePath, "Start").Data);

        var reverted = await engine.RevertAsync(applied.JournalPath!, null, default);
        Assert.Equal(0, reverted.FailedActions);
        var restored = registry.Read("HKLM", policyPath, "DeferFeatureUpdates");
        Assert.True(restored.Exists);
        Assert.Equal("0", restored.Data);
        Assert.Equal("4", registry.Read("HKLM", servicePath, "Start").Data);
    }

    [Fact]
    public async Task UpdateProfilesSwitchAndReportApplied()
    {
        var registry = new FakeRegistry();
        var engine = TestEnvironment.CreateEngine(registry);
        var balanced = engine.Tweaks.Single(t => t.Id == "updates.balanced");
        var defaults = engine.Tweaks.Single(t => t.Id == "updates.default");
        var disable = engine.Tweaks.Single(t => t.Id == "updates.disable");

        var first = await engine.ApplyAsync([balanced], new ApplyOptions { CreateRestorePoint = false }, null, default);
        Assert.Equal(0, first.FailedActions);
        Assert.Equal(TweakState.Applied, await engine.DetectAsync(balanced, default));
        Assert.NotEqual(TweakState.Applied, await engine.DetectAsync(defaults, default));

        var second = await engine.ApplyAsync([defaults], new ApplyOptions { CreateRestorePoint = false }, null, default);
        Assert.Equal(0, second.FailedActions);
        Assert.Equal(TweakState.Applied, await engine.DetectAsync(defaults, default));
        Assert.NotEqual(TweakState.Applied, await engine.DetectAsync(balanced, default));

        var third = await engine.ApplyAsync([disable], new ApplyOptions { CreateRestorePoint = false }, null, default);
        Assert.Equal(0, third.FailedActions);
        Assert.Equal(TweakState.Applied, await engine.DetectAsync(disable, default));
        Assert.NotEqual(TweakState.Applied, await engine.DetectAsync(defaults, default));
        Assert.NotEqual(TweakState.Applied, await engine.DetectAsync(balanced, default));
    }

    [Fact]
    public async Task EveryRegistryOnlyTweakRoundTrips()
    {
        var failures = new List<string>();
        var catalog = TweakCatalog.LoadDefault();

        foreach (var tweak in catalog.Tweaks.Where(t =>
                     t.Actions.All(a => a.Type.Equals("registry", StringComparison.OrdinalIgnoreCase))))
        {
            var registry = new FakeRegistry();
            var engine = TestEnvironment.CreateEngine(registry);
            var item = engine.Tweaks.Single(t => t.Id == tweak.Id);

            var before = await engine.DetectAsync(item, default);
            if (before != TweakState.NotApplied)
            {
                failures.Add($"{tweak.Id}: initial state {before}");
                continue;
            }

            var applied = await engine.ApplyAsync([item], new ApplyOptions { CreateRestorePoint = false }, null, default);
            if (applied.FailedActions != 0 || applied.AppliedActions != item.Actions.Count)
            {
                failures.Add($"{tweak.Id}: apply {applied.AppliedActions}/{applied.FailedActions}");
                continue;
            }

            var after = await engine.DetectAsync(item, default);
            if (after != TweakState.Applied)
            {
                failures.Add($"{tweak.Id}: state after apply {after}");
                continue;
            }

            var reverted = await engine.RevertAsync(applied.JournalPath!, null, default);
            if (reverted.RevertedActions == 0)
            {
                failures.Add($"{tweak.Id}: revert did nothing");
                continue;
            }

            if (await engine.DetectAsync(item, default) == TweakState.Applied)
            {
                failures.Add($"{tweak.Id}: still applied after revert");
            }
        }

        Assert.Empty(failures);
    }
}
