using PowerTimer.Core;
using PowerTimer.Services;

namespace PowerTimer.Tests;

public class SimulationTests
{
    [Theory]
    [InlineData("")]
    [InlineData("--simulate")]
    [InlineData("--unknown")]
    [InlineData("--real")]
    [InlineData("--real --simulate")]
    public async Task StartupOnlyRecordsSimulation(string arguments)
    {
        var executor = Assert.IsType<SimulationExecutor>(App.SelectExecutor(
            arguments.Split(' ', StringSplitOptions.RemoveEmptyEntries)));
        var id = Guid.NewGuid();
        var result = await executor.ExecuteAsync(id, PowerAction.Sleep);
        Assert.Equal(ExecutionStatus.Simulated, result.Status);
        Assert.Equal((id, PowerAction.Sleep), executor.LastRequest);
    }
}
