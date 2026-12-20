namespace PowerTimer.Core;

public sealed class TimerCoordinator(ITimeSource time, IPowerExecutor executor)
{
    private readonly Lock gate = new();
    private TimeSpan deadline;
    private TimeSpan? suspendedAt;
    private TimerSnapshot snapshot = TimerSnapshot.Idle;

    public event Action<TimerSnapshot>? Changed;
    public TimerSnapshot Snapshot { get { lock (gate) return snapshot; } }

    public bool Start(PowerAction action, TimeSpan duration)
    {
        lock (gate)
        {
            if (suspendedAt.HasValue || snapshot.IsActive || snapshot.State == TimerState.Executing
                || duration < TimeSpan.FromMinutes(1) || duration > TimeSpan.FromDays(1)
                || duration.Ticks % TimeSpan.TicksPerMinute != 0 || !Enum.IsDefined(action)
                || !executor.Supports(action))
                return false;

            deadline = time.Elapsed + duration;
            snapshot = TimerSnapshot.Idle with { Id = Guid.NewGuid(), Action = action };
            PublishActive(duration);
            return true;
        }
    }

    public void Reset()
    {
        lock (gate)
        {
            if (!snapshot.IsActive && snapshot.State != TimerState.Executing)
                Publish(TimerSnapshot.Idle);
        }
    }

    public void Suspend()
    {
        lock (gate) suspendedAt = time.Elapsed;
    }

    public Task ResumeAsync(TimeSpan? wakeElapsed = null) =>
        EvaluateAsync(null, resume: true, wakeElapsed: wakeElapsed);

    public Task TickAsync(Guid id) => EvaluateAsync(id);

    public Task<bool> CancelAsync(Guid id) => EvaluateAsync(id, cancel: true);

    public Task<bool> AddAsync(Guid id, int minutes) => EvaluateAsync(id, minutes);

    private async Task<bool> EvaluateAsync(Guid? id, int? minutes = null, bool cancel = false,
        bool resume = false, TimeSpan? wakeElapsed = null)
    {
        TimerSnapshot pending;
        lock (gate)
        {
            var suspension = suspendedAt;
            if (resume) suspendedAt = null;
            if (suspendedAt.HasValue || !snapshot.IsActive || (id.HasValue && snapshot.Id != id))
                return false;

            var now = time.Elapsed;
            var remaining = TimerDuration.Remaining(deadline, now);
            if (remaining > TimeSpan.Zero)
            {
                if (cancel)
                {
                    Publish(snapshot with { State = TimerState.Cancelled, Remaining = remaining, TargetLocal = null });
                    return true;
                }
                bool extend = minutes is int value && TimerDuration.CanAdd(remaining, value);
                if (extend)
                {
                    var extra = TimeSpan.FromMinutes(minutes.GetValueOrDefault());
                    remaining += extra;
                    deadline += extra;
                }
                PublishActive(remaining);
                return extend;
            }

            var wake = wakeElapsed ?? time.LastWakeElapsed;
            if (resume && (wake is null || wake <= suspension || (suspension is null && wakeElapsed is null)))
                wake = now;
            if (now - deadline > TimeSpan.FromSeconds(5) || wake >= deadline)
            {
                Publish(snapshot with { State = TimerState.Missed, Remaining = TimeSpan.Zero, TargetLocal = null });
                return false;
            }

            pending = snapshot with { State = TimerState.Executing, Remaining = TimeSpan.Zero, TargetLocal = null };
            Publish(pending);
        }

        ExecutionResult result;
        try
        {
            result = executor.Supports(pending.Action)
                ? await executor.ExecuteAsync(pending.Id, pending.Action)
                : new ExecutionResult(ExecutionStatus.Unsupported, "Tindakan sudah tidak tersedia.");
        }
        catch (Exception)
        {
            result = new ExecutionResult(ExecutionStatus.Failed, "Permintaan daya gagal diproses.");
        }

        lock (gate)
        {
            var state = result.Status is ExecutionStatus.Requested or ExecutionStatus.Simulated
                ? TimerState.Completed : TimerState.Failed;
            Publish(pending with { State = state, Result = result });
        }
        return false;
    }

    private void PublishActive(TimeSpan remaining)
    {
        bool warning = remaining <= TimeSpan.FromMinutes(1);
        bool entering = warning && snapshot.State != TimerState.Warning;
        Publish(snapshot with
        {
            State = warning ? TimerState.Warning : TimerState.Running,
            Remaining = remaining,
            TargetLocal = TimerDuration.Target(time, remaining),
            WarningPhase = snapshot.WarningPhase + (entering ? 1 : 0)
        });
    }

    private void Publish(TimerSnapshot next)
    {
        snapshot = next;
        Changed?.Invoke(next);
    }
}
