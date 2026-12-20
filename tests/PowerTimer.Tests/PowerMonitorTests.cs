using System.Windows.Threading;
using Microsoft.Win32;
using PowerTimer.Core;
using PowerTimer.Services;

namespace PowerTimer.Tests;

public sealed class PowerMonitorTests
{
    [Theory]
    [InlineData(50, TimerState.Warning)]
    [InlineData(60, TimerState.Missed)]
    [InlineData(62, TimerState.Missed)]
    public void SuspendBlocksTicksUntilResume(int wakeSeconds, TimerState expected)
    {
        var events = new FakeEvents();
        var clock = new FakeClock();
        var executor = new FakeExecutor();
        var timer = new TimerCoordinator(clock, executor);
        using var monitor = events.Connect(timer);
        Assert.True(timer.Start(PowerAction.Sleep, TimeSpan.FromMinutes(1)));
        events.Send(PowerModes.Suspend);
        clock.Elapsed = TimeSpan.FromSeconds(wakeSeconds);
        events.Send(PowerModes.StatusChange);
        Assert.True(timer.TickAsync(timer.Snapshot.Id).IsCompletedSuccessfully);
        Assert.Equal(TimeSpan.FromMinutes(1), timer.Snapshot.Remaining);
        events.Send(PowerModes.Resume);
        Assert.Equal(expected, timer.Snapshot.State);
        Assert.Equal(TimeSpan.FromSeconds(Math.Max(0, 60 - wakeSeconds)), timer.Snapshot.Remaining);
        Assert.Equal(0, executor.Calls);
    }

    [Fact]
    public void WakeEvidenceProtectsTickBeforeResumeAndDisposeDetaches()
    {
        var events = new FakeEvents();
        var clock = new FakeClock();
        var executor = new FakeExecutor();
        var timer = new TimerCoordinator(clock, executor);
        using var monitor = events.Connect(timer);
        Assert.True(timer.Start(PowerAction.Sleep, TimeSpan.FromMinutes(1)));
        clock.LastWakeElapsed = clock.Elapsed = TimeSpan.FromSeconds(61);
        Assert.True(timer.TickAsync(timer.Snapshot.Id).IsCompletedSuccessfully);
        events.Send(PowerModes.Resume);
        Assert.Equal(TimerState.Missed, timer.Snapshot.State);
        Assert.Equal(0, executor.Calls);
        events.Post(PowerModes.Suspend);
        monitor.Dispose();
        events.Drain();
        Assert.False(events.HasSubscriber);
        Assert.True(timer.Start(PowerAction.Sleep, TimeSpan.FromMinutes(1)));
    }

    private sealed class FakeEvents
    {
        private readonly Dispatcher dispatcher = Dispatcher.CurrentDispatcher;
        private event PowerModeChangedEventHandler? Changed;
        public bool HasSubscriber => Changed != null;

        public PowerMonitor Connect(TimerCoordinator timer) =>
            new(timer, dispatcher, handler => Changed += handler, handler => Changed -= handler);

        public void Post(PowerModes mode) => Changed?.Invoke(this, new PowerModeChangedEventArgs(mode));

        public void Send(PowerModes mode)
        {
            Post(mode);
            Drain();
        }

        public void Drain() => dispatcher.Invoke(() => { }, DispatcherPriority.Background);
    }

    private sealed class FakeClock : ITimeSource
    {
        public TimeSpan Elapsed { get; set; }
        public TimeSpan? LastWakeElapsed { get; set; }
        public DateTimeOffset UtcNow => DateTimeOffset.UnixEpoch + Elapsed;
        public DateTimeOffset ToLocal(DateTimeOffset utc) => utc;
    }

    private sealed class FakeExecutor : IPowerExecutor
    {
        public int Calls { get; private set; }
        public bool Supports(PowerAction action) => true;
        public Task<ExecutionResult> ExecuteAsync(Guid timerId, PowerAction action)
        {
            Calls++;
            return Task.FromResult(new ExecutionResult(ExecutionStatus.Simulated));
        }
    }
}
