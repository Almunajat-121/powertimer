namespace PowerTimer.Core;

public enum TimerState { Idle, Running, Warning, Executing, Cancelled, Completed, Failed, Missed }

public sealed record TimerSnapshot(Guid Id, TimerState State, PowerAction Action, TimeSpan Remaining,
    DateTimeOffset? TargetLocal, int WarningPhase, ExecutionResult? Result)
{
    public bool IsActive => State is TimerState.Running or TimerState.Warning;
    public static TimerSnapshot Idle { get; } = new(Guid.Empty, TimerState.Idle, default, default, null, 0, null);
}
