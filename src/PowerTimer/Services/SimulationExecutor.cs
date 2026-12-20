using PowerTimer.Core;

namespace PowerTimer.Services;

public sealed class SimulationExecutor : IPowerExecutor
{
    public (Guid Id, PowerAction Action)? LastRequest { get; private set; }

    public bool Supports(PowerAction action) => Enum.IsDefined(action);

    public Task<ExecutionResult> ExecuteAsync(Guid timerId, PowerAction action)
    {
        if (!Supports(action))
            return Task.FromResult(new ExecutionResult(ExecutionStatus.Unsupported));

        LastRequest = (timerId, action);
        return Task.FromResult(new ExecutionResult(ExecutionStatus.Simulated));
    }
}
