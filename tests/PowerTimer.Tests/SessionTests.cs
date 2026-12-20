using PowerTimer.Core;
using PowerTimer.Services;

namespace PowerTimer.Tests;

public class SessionTests
{
    [Fact]
    public void SecondLaunchSignalsFirstInstance()
    {
        var name = $"PowerTimerTest{Guid.NewGuid():N}";
        using var first = new SessionInstance(name);
        using var activated = new ManualResetEventSlim();
        first.Listen(activated.Set);
        using var second = new SessionInstance(name);
        Assert.True(first.IsFirst);
        Assert.False(second.IsFirst);
        Assert.True(second.RequestActivation());
        Assert.True(activated.Wait(TimeSpan.FromSeconds(5)));
    }

    [Fact]
    public async Task OnlyExplicitExitCancelsActiveTimer()
    {
        var simulation = new SimulationExecutor();
        var timer = new TimerCoordinator(new SystemTimeSource(), simulation);
        timer.Start(PowerAction.Sleep, TimeSpan.FromMinutes(15));
        var before = timer.Snapshot;
        Assert.False(await ExitPolicy.CanExitAsync(timer, () => false));
        Assert.Equal(before, timer.Snapshot);
        Assert.True(await ExitPolicy.CanExitAsync(timer, () => true));
        Assert.Equal(TimerState.Cancelled, timer.Snapshot.State);
        Assert.Null(simulation.LastRequest);
    }
}
