namespace PowerTimer.Core;

public enum ExecutionStatus { Simulated, Requested, Unsupported, Denied, Failed }

public sealed record ExecutionResult(ExecutionStatus Status, string? Reason = null);

public interface IPowerExecutor
{
    bool Supports(PowerAction action);
    Task<ExecutionResult> ExecuteAsync(Guid timerId, PowerAction action);
}
