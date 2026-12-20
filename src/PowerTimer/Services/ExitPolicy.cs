using PowerTimer.Core;

namespace PowerTimer.Services;

public static class ExitPolicy
{
    public static async Task<bool> CanExitAsync(TimerCoordinator timer, Func<bool> confirm)
    {
        var current = timer.Snapshot;
        if (!current.IsActive) return current.State != TimerState.Executing;
        return confirm() && await timer.CancelAsync(current.Id);
    }
}
