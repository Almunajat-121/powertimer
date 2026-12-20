namespace PowerTimer.Core;

public interface ITimeSource
{
    TimeSpan Elapsed { get; }
    TimeSpan? LastWakeElapsed => null;
    DateTimeOffset UtcNow { get; }
    DateTimeOffset ToLocal(DateTimeOffset utc);
}
