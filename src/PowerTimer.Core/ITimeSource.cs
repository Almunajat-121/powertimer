namespace PowerTimer.Core;

public interface ITimeSource
{
    TimeSpan Elapsed { get; }
    DateTimeOffset UtcNow { get; }
    DateTimeOffset ToLocal(DateTimeOffset utc);
}
