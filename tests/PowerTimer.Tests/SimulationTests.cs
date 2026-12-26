using PowerTimer.Core;
using PowerTimer.Services;

namespace PowerTimer.Tests;

public class SimulationTests
{
    [Theory]
    [InlineData("", true, true)]
    [InlineData("", false, false)]
    [InlineData("--real", false, true)]
    [InlineData("--real", true, true)]
    [InlineData("--simulate", true, false)]
    [InlineData("--real --simulate", true, false)]
    [InlineData("--simulate --real", true, false)]
    [InlineData("--test-profile", true, false)]
    [InlineData("--real --test-profile", true, false)]
    [InlineData("--unknown", true, false)]
    public void OnlyExplicitOrPortableDefaultRequestsRealPower(string arguments, bool portable, bool expected)
    {
        var args = arguments.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        Assert.Equal(expected, App.RequestsRealPower(args, portable));
    }

    [Theory]
    [InlineData("")]
    [InlineData("--simulate")]
    [InlineData("--unknown")]
    [InlineData("--real")]
    [InlineData("--real --simulate")]
    [InlineData("--test-profile")]
    [InlineData("--simulate --test-profile")]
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
