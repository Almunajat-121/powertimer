using System.IO;
using System.Text.Json;
using PowerTimer.Core;
using PowerTimer.Services;
using PowerTimer.ViewModels;

namespace PowerTimer.Tests;

public sealed class SettingsStoreTests : IDisposable
{
    private readonly DirectoryInfo folder = Directory.CreateTempSubdirectory("PowerTimerTests-");
    private string FilePath => Path.Combine(folder.FullName, "settings.json");

    [Fact]
    public async Task ThemePersistsWithoutChangingTimerPreferences()
    {
        var path = Path.Combine(folder.FullName, "theme.txt");
        Assert.Equal(ThemeChoice.System, await ThemePreference.LoadAsync(path));
        foreach (var theme in Enum.GetValues<ThemeChoice>())
        {
            await ThemePreference.SaveAsync(path, theme);
            Assert.Equal(theme, await ThemePreference.LoadAsync(path));
        }
        await File.WriteAllTextAsync(path, "invalid");
        Assert.Equal(ThemeChoice.System, await ThemePreference.LoadAsync(path));
        Assert.False(File.Exists(FilePath));
    }

    [Fact]
    public async Task MissingSettingsReturnDefaultsWithoutWriting()
    {
        var store = new SettingsStore(FilePath);
        Assert.Equal(new SettingsResult(PowerAction.Shutdown, 30), await store.LoadAsync());
        Assert.False(File.Exists(FilePath));
    }

    [Theory]
    [InlineData("{")]
    [InlineData("null")]
    [InlineData("""{"schemaVersion":1,"lastAction":"Unknown","durationMinutes":5}""")]
    [InlineData("""{"schemaVersion":1,"lastAction":"1","durationMinutes":5}""")]
    [InlineData("""{"schemaVersion":1,"lastAction":"Sleep","durationMinutes":1441}""")]
    [InlineData("""{"schemaVersion":1,"lastAction":"Sleep","durationMinutes":0}""")]
    public async Task InvalidSettingsAreReportedAndRecoverable(string data)
    {
        await File.WriteAllTextAsync(FilePath, data);
        var store = new SettingsStore(FilePath);
        var result = await store.LoadAsync();
        Assert.Equal(PowerAction.Shutdown, result.Action);
        Assert.Equal(30, result.DurationMinutes);
        Assert.NotNull(result.Warning);
        Assert.True(await store.SaveAsync(PowerAction.Restart, 120));
    }

    [Fact]
    public async Task NewerSchemaWrittenAfterLoadIsPreserved()
    {
        var store = new SettingsStore(FilePath);
        await store.LoadAsync();
        const string newer = """{"schemaVersion":2,"other":"future"}""";
        await File.WriteAllTextAsync(FilePath, newer);
        Assert.False(await store.SaveAsync(PowerAction.Restart, 120));
        Assert.NotNull((await store.LoadAsync()).Warning);
        Assert.Equal(newer, await File.ReadAllTextAsync(FilePath));
        Assert.Single(folder.GetFiles());
    }

    [Fact]
    public async Task UnwritableDestinationReturnsFailure()
    {
        await File.WriteAllTextAsync(FilePath, "occupied");
        var store = new SettingsStore(Path.Combine(FilePath, "settings.json"));
        Assert.False(await store.SaveAsync(PowerAction.Sleep, 10));
        Assert.Equal("occupied", await File.ReadAllTextAsync(FilePath));
    }

    [Fact]
    public async Task CancelledTimerReopensIdleInSimulationWithOnlyPreferences()
    {
        var clock = new SystemTimeSource();
        var executor = new SimulationExecutor();
        var timer = new TimerCoordinator(clock, executor);
        var view = new MainViewModel(timer, clock, executor, new SettingsStore(FilePath));
        view.SelectedAction = view.Actions.Single(a => a.Action == PowerAction.Restart);
        view.PresetCommand.Execute("120");
        view.StartCommand.Execute(null);
        Assert.True(view.IsActive);
        view.CancelCommand.Execute(null);
        await view.PendingSave;
        Assert.Equal(TimerState.Cancelled, timer.Snapshot.State);
        Assert.Null(executor.LastRequest);

        using var json = JsonDocument.Parse(await File.ReadAllBytesAsync(FilePath));
        Assert.Equal(new[] { "durationMinutes", "lastAction", "schemaVersion" },
            json.RootElement.EnumerateObject().Select(p => p.Name).Order(StringComparer.Ordinal));
        var next = new TimerCoordinator(clock, executor);
        var reopened = new MainViewModel(next, clock, executor);
        reopened.Restore(await new SettingsStore(FilePath).LoadAsync());
        Assert.Equal(TimerState.Idle, next.Snapshot.State);
        Assert.True(reopened.IsSimulation);
        Assert.Equal(PowerAction.Restart, reopened.SelectedAction?.Action);
        Assert.Equal(120, reopened.PresetMinutes);
    }

    [Fact]
    public async Task ReopeningRetainsOnlyActionDurationAndVersion()
    {
        var store = new SettingsStore(FilePath);
        Assert.True(await store.SaveAsync(PowerAction.Restart, 1));
        Assert.True(await store.SaveAsync(PowerAction.Hibernate, 1440));
        Assert.False(await store.SaveAsync(PowerAction.Sleep, -1));
        Assert.False(await store.SaveAsync((PowerAction)100, 30));
        Assert.Single(folder.GetFiles());
        using var json = JsonDocument.Parse(await File.ReadAllBytesAsync(FilePath));
        var root = json.RootElement;
        Assert.Equal(3, root.EnumerateObject().Count());
        Assert.Equal(1, root.GetProperty("schemaVersion").GetInt32());
        var reopened = new SettingsStore(FilePath);
        Assert.Equal(new SettingsResult(PowerAction.Hibernate, 1440), await reopened.LoadAsync());
    }

    public void Dispose() => folder.Delete(recursive: true);
}
