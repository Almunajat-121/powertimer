namespace PowerTimer.Core.Tests;

internal sealed class FakeTimeSource : ITimeSource
{
    public TimeSpan Elapsed { get; private set; }
    public TimeSpan? LastWakeElapsed { get; set; }
    public TimeSpan Offset { get; set; } = TimeSpan.FromHours(8);
    public DateTimeOffset UtcNow { get; set; } = new(2026, 12, 20, 15, 44, 22, TimeSpan.Zero);
    public DateTimeOffset ToLocal(DateTimeOffset utc) => utc.ToOffset(Offset);

    public void Advance(TimeSpan delta)
    {
        Elapsed += delta;
        UtcNow += delta;
    }
}
