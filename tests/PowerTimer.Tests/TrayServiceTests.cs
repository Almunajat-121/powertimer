using PowerTimer.Core;
using PowerTimer.Services;
using PowerTimer.ViewModels;

namespace PowerTimer.Tests;

public class TrayServiceTests
{
    private sealed class Clock : ITimeSource
    {
        public TimeSpan Elapsed { get; set; }
        public DateTimeOffset UtcNow => DateTimeOffset.UnixEpoch + Elapsed;
        public DateTimeOffset ToLocal(DateTimeOffset utc) => utc;
    }

    private sealed class Surface : ITraySurface
    {
        public event Action<string>? Extend;
        public event Action? Cancel;
        public TrayState State { get; private set; } = null!;
        public List<Action> Clicks { get; } = [];
        public bool FailDisplay { get; set; }
        public bool FailNotification { get; set; }
        public int Dismissed { get; private set; }
        public bool Disposed { get; private set; }
        public void AddTime() => Extend?.Invoke("15");
        public void Stop() => Cancel?.Invoke();

        public void Display(TrayState state)
        {
            if (FailDisplay) throw new InvalidOperationException();
            State = state;
        }

        public void Notify(string title, string body, Action clicked)
        {
            Assert.Contains("SIMULASI", title);
            Assert.Contains(State.Target, body);
            Assert.DoesNotContain("detik", body);
            Clicks.Add(clicked);
            if (FailNotification) throw new InvalidOperationException();
        }

        public void Dismiss() => Dismissed++;
        public void Dispose() => Disposed = true;
    }

    private readonly Surface surface = new();
    private readonly SimulationExecutor executor = new();
    private readonly Clock clock = new();
    private readonly TimerCoordinator timer;
    private readonly MainViewModel view;

    public TrayServiceTests()
    {
        timer = new TimerCoordinator(clock, executor);
        view = new MainViewModel(timer, clock, executor);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task WindowAndTrayShareOneTimer(bool viaTray)
    {
        using var tray = new TrayService(timer, view, () => { }, () => surface);
        view.StartCommand.Execute(null);
        Guid id = timer.Snapshot.Id;
        if (viaTray) surface.AddTime(); else view.AddCommand.Execute("15");
        Assert.Equal("00:45:00", view.Remaining);
        Assert.Contains(view.Remaining, surface.State.Status);
        Assert.Equal(view.Target, surface.State.Target);
        Assert.Equal(id, timer.Snapshot.Id);
        if (viaTray) view.CancelCommand.Execute(null); else surface.Stop();
        Assert.False(surface.State.Active);
        clock.Elapsed = TimeSpan.FromMinutes(45);
        await timer.TickAsync(id);
        Assert.Null(executor.LastRequest);
        Assert.Equal(TimerState.Cancelled, timer.Snapshot.State);
    }

    [Fact]
    public async Task OldWarningCannotOpenWindowDuringNextPhase()
    {
        int opened = 0;
        using var tray = new TrayService(timer, view, () => opened++, () => surface);
        view.Minutes = "1";
        view.StartCommand.Execute(null);
        await timer.TickAsync(timer.Snapshot.Id);
        var old = Assert.Single(surface.Clicks);
        surface.AddTime();
        Assert.Equal(1, surface.Dismissed);
        clock.Elapsed = TimeSpan.FromMinutes(15);
        await timer.TickAsync(timer.Snapshot.Id);
        Assert.Equal(2, surface.Clicks.Count);
        old();
        Assert.Equal(0, opened);
        surface.Clicks[1]();
        Assert.Equal(1, opened);
        surface.Stop();
        surface.Clicks[1]();
        Assert.Equal(1, opened);
    }

    [Fact]
    public async Task NotificationFailurePreservesWindowWarningAndTray()
    {
        surface.FailNotification = true;
        using var tray = new TrayService(timer, view, () => { }, () => surface);
        view.Minutes = "1";
        view.StartCommand.Execute(null);
        await timer.TickAsync(timer.Snapshot.Id);
        Assert.Single(surface.Clicks);
        Assert.True(view.IsWarning);
        Assert.True(tray.IsAvailable);
        surface.Stop();
        Assert.True(view.IsTerminal);
    }

    [Fact]
    public void IconFailureSignalsFallbackAndKeepsWindowCommandsUsable()
    {
        using var tray = new TrayService(timer, view, () => { }, () => surface);
        bool failed = false;
        tray.Failed += () => failed = true;
        surface.FailDisplay = true;
        view.StartCommand.Execute(null);
        Assert.True(failed);
        Assert.True(surface.Disposed);
        Assert.False(tray.IsAvailable);
        view.CancelCommand.Execute(null);
        Assert.True(view.IsTerminal);
    }

    [Fact]
    public void MissingIconAtStartupDisablesTray()
    {
        using var tray = new TrayService(timer, view, () => { }, () => throw new InvalidOperationException());
        Assert.False(tray.IsAvailable);
    }
}
