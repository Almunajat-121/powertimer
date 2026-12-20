namespace PowerTimer.Core.Tests;

public class TimerCoordinatorTests
{
    private readonly FakeTimeSource time = new();
    private readonly FakeExecutor executor = new();
    private readonly TimerCoordinator timer;

    public TimerCoordinatorTests() => timer = new(time, executor);

    private Guid Start(int minutes = 1, PowerAction action = PowerAction.Shutdown)
    {
        Assert.True(timer.Start(action, TimeSpan.FromMinutes(minutes)));
        return timer.Snapshot.Id;
    }

    [Fact]
    public async Task CancellationJustBeforeDeadlinePreventsExecution()
    {
        var id = Start();
        time.Advance(TimeSpan.FromMilliseconds(59999));
        Assert.True(await timer.CancelAsync(id));
        time.Advance(TimeSpan.FromMinutes(1));
        await timer.TickAsync(id);
        Assert.Equal(TimerState.Cancelled, timer.Snapshot.State);
        Assert.Empty(executor.Calls);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task DeadlineTakesPriorityOverChanges(bool cancel)
    {
        var id = Start();
        time.Advance(TimeSpan.FromMinutes(1));
        Assert.False(await (cancel ? timer.CancelAsync(id) : timer.AddAsync(id, 5)));
        Assert.Single(executor.Calls);
    }

    [Fact]
    public async Task PendingExecutionCannotBeReplacedOrDuplicated()
    {
        var completion = new TaskCompletionSource<ExecutionResult>(TaskCreationOptions.RunContinuationsAsynchronously);
        executor.Send = () => completion.Task;
        var id = Start();
        Assert.False(timer.Start(PowerAction.Sleep, TimeSpan.FromMinutes(10)));
        time.Advance(TimeSpan.FromMinutes(1));
        var pending = timer.TickAsync(id);
        await timer.TickAsync(id);
        Assert.False(await timer.CancelAsync(id));
        timer.Reset();
        Assert.False(timer.Start(PowerAction.Sleep, TimeSpan.FromMinutes(10)));
        Assert.Equal(TimerState.Executing, timer.Snapshot.State);
        completion.SetResult(new(ExecutionStatus.Simulated));
        await pending;
        await timer.TickAsync(id);
        Assert.Equal(TimerState.Completed, timer.Snapshot.State);
        Assert.Single(executor.Calls);
    }

    [Fact]
    public async Task StaleCommandsDoNotAffectNewTimer()
    {
        var old = Start();
        await timer.CancelAsync(old);
        Start();
        var current = timer.Snapshot;
        time.Advance(TimeSpan.FromMinutes(1));
        await timer.TickAsync(old);
        Assert.False(await timer.CancelAsync(old));
        Assert.False(await timer.AddAsync(old, 5));
        Assert.Equal(current, timer.Snapshot);
        Assert.Empty(executor.Calls);
    }

    [Theory]
    [InlineData(-600, TimerState.Running)]
    [InlineData(0, TimerState.Missed)]
    [InlineData(2, TimerState.Missed)]
    public async Task ResumeEvaluatesBeforeQueuedTicks(int seconds, TimerState state)
    {
        var id = Start(20);
        time.LastWakeElapsed = TimeSpan.Zero;
        timer.Suspend();
        time.Advance(TimeSpan.FromSeconds(1200 + seconds));
        await timer.TickAsync(id);
        Assert.True(timer.Snapshot.IsActive);
        await timer.ResumeAsync();
        Assert.Equal(state, timer.Snapshot.State);
        Assert.Equal(TimeSpan.FromSeconds(Math.Max(0, -seconds)), timer.Snapshot.Remaining);
        Assert.Empty(executor.Calls);
    }

    [Fact]
    public async Task StaleWakeEvidenceBeforeSuspensionCannotAuthorizeExecution()
    {
        Start();
        time.LastWakeElapsed = TimeSpan.Zero;
        time.Advance(TimeSpan.FromSeconds(12));
        timer.Suspend();
        time.Advance(TimeSpan.FromSeconds(49));
        await timer.ResumeAsync();
        Assert.Equal(TimerState.Missed, timer.Snapshot.State);
        Assert.Empty(executor.Calls);
    }

    [Fact]
    public async Task SystemWakeEvidenceProtectsAgainstOutOfOrderEvents()
    {
        var id = Start();
        time.Advance(TimeSpan.FromSeconds(62));
        time.LastWakeElapsed = time.Elapsed;
        await timer.TickAsync(id);
        await timer.ResumeAsync();
        Assert.Equal(TimerState.Missed, timer.Snapshot.State);
        Assert.Empty(executor.Calls);
    }

    [Theory]
    [InlineData(5000, TimerState.Completed, 1)]
    [InlineData(5001, TimerState.Missed, 0)]
    public async Task LateTickHonorsExactGraceLimit(int milliseconds, TimerState state, int calls)
    {
        var id = Start();
        time.Advance(TimeSpan.FromMilliseconds(60000 + milliseconds));
        await timer.TickAsync(id);
        Assert.Equal(state, timer.Snapshot.State);
        Assert.Equal(calls, executor.Calls.Count);
    }

    [Fact]
    public async Task WarningPhaseIncrementsOnlyOnEntry()
    {
        var id = Start();
        Assert.Equal(1, timer.Snapshot.WarningPhase);
        time.Advance(TimeSpan.FromSeconds(1));
        await timer.TickAsync(id);
        time.Advance(TimeSpan.FromSeconds(39));
        await timer.TickAsync(id);
        Assert.Equal(1, timer.Snapshot.WarningPhase);
        Assert.True(await timer.AddAsync(id, 5));
        Assert.Equal(TimerState.Running, timer.Snapshot.State);
        Assert.Equal(TimeSpan.FromSeconds(320), timer.Snapshot.Remaining);
        time.Advance(TimeSpan.FromSeconds(260));
        await timer.TickAsync(id);
        Assert.Equal(TimerState.Warning, timer.Snapshot.State);
        Assert.Equal(2, timer.Snapshot.WarningPhase);
    }

    [Theory]
    [InlineData(ExecutionStatus.Unsupported)]
    [InlineData(ExecutionStatus.Denied)]
    [InlineData(ExecutionStatus.Failed)]
    [InlineData(null)]
    public async Task ExecutionFailureIsTerminal(ExecutionStatus? status)
    {
        executor.Send = () => status is null ? throw new InvalidOperationException()
            : Task.FromResult(new ExecutionResult(status.Value, "Gagal"));
        var id = Start();
        time.Advance(TimeSpan.FromMinutes(1));
        await timer.TickAsync(id);
        await timer.TickAsync(id);
        Assert.Equal(TimerState.Failed, timer.Snapshot.State);
        Assert.False(string.IsNullOrWhiteSpace(timer.Snapshot.Result?.Reason));
        Assert.Single(executor.Calls);
    }

    [Theory]
    [InlineData(PowerAction.Shutdown, ExecutionStatus.Simulated)]
    [InlineData(PowerAction.Restart, ExecutionStatus.Simulated)]
    [InlineData(PowerAction.Sleep, ExecutionStatus.Requested)]
    [InlineData(PowerAction.Hibernate, ExecutionStatus.Requested)]
    public async Task ExecutionPreservesIdActionAndResult(PowerAction action, ExecutionStatus status)
    {
        executor.Send = () => Task.FromResult(new ExecutionResult(status));
        var id = Start(action: action);
        time.Advance(TimeSpan.FromMinutes(1));
        await timer.TickAsync(id);
        Assert.Equal((id, action), Assert.Single(executor.Calls));
        Assert.Equal(status, timer.Snapshot.Result?.Status);
    }

    [Fact]
    public async Task ExtensionUsesFreshTimeAndRejectsOverflowWithoutClamping()
    {
        var id = Start(1440);
        time.Advance(TimeSpan.FromMinutes(10));
        Assert.False(await timer.AddAsync(id, 15));
        Assert.Equal(TimeSpan.FromMinutes(1430), timer.Snapshot.Remaining);
        Assert.True(await timer.AddAsync(id, 5));
        Assert.Equal(TimeSpan.FromMinutes(1435), timer.Snapshot.Remaining);
    }

    private sealed class FakeExecutor : IPowerExecutor
    {
        public List<(Guid, PowerAction)> Calls { get; } = [];
        public Func<Task<ExecutionResult>> Send { get; set; } =
            () => Task.FromResult(new ExecutionResult(ExecutionStatus.Simulated));
        public bool Supports(PowerAction action) => true;
        public Task<ExecutionResult> ExecuteAsync(Guid timerId, PowerAction action)
        {
            Calls.Add((timerId, action));
            return Send();
        }
    }
}
