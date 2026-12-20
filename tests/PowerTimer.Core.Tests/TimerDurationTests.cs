namespace PowerTimer.Core.Tests;

public class TimerDurationTests
{
    [Theory]
    [InlineData("00", "00", 0)]
    [InlineData("00", "01", 1)]
    [InlineData("23", "59", 1439)]
    [InlineData("24", "00", 1440)]
    [InlineData("24", "01", 0)]
    [InlineData("01", "60", 0)]
    [InlineData("-1", "00", 0)]
    [InlineData("", "01", 0)]
    [InlineData("1", "1.0", 0)]
    [InlineData("1", " 1", 0)]
    public void ParseAcceptsOnlyValidWholeMinutes(string hours, string minutes, int expected)
    {
        Assert.Equal(expected != 0, TimerDuration.TryParse(hours, minutes, out var duration));
        Assert.Equal(TimeSpan.FromMinutes(expected), duration);
    }

    [Fact]
    public void ExtensionMovesNextDayTargetWithoutRestarting()
    {
        var clock = new FakeTimeSource();
        var deadline = clock.Elapsed + TimeSpan.FromHours(2);
        var expected = new DateTimeOffset(2026, 12, 21, 1, 44, 22, clock.Offset);
        Assert.Equal(expected, TimerDuration.Target(clock, deadline - clock.Elapsed));
        clock.Advance(TimeSpan.FromMinutes(30));
        deadline += TimeSpan.FromMinutes(15);
        var remaining = TimerDuration.Remaining(deadline, clock.Elapsed);
        Assert.Equal("01:45:00", TimerDuration.Format(remaining));
        Assert.Equal(expected.AddMinutes(15), TimerDuration.Target(clock, remaining));
    }

    [Fact]
    public void ExtensionChecksExactLimit()
    {
        var remaining = TimeSpan.FromMinutes(1430);
        Assert.False(TimerDuration.CanAdd(remaining, 15));
        Assert.True(TimerDuration.CanAdd(remaining, 5));
        Assert.Equal("23:55:00", TimerDuration.Format(remaining + TimeSpan.FromMinutes(5)));
        Assert.True(TimerDuration.CanAdd(TimeSpan.FromMinutes(1425), 15));
        Assert.False(TimerDuration.CanAdd(TimeSpan.FromMinutes(1425) + TimeSpan.FromTicks(1), 15));
    }

    [Fact]
    public void WallTimeAndZoneChangeOnlyAffectDisplayedTarget()
    {
        var clock = new FakeTimeSource();
        var deadline = TimeSpan.FromMinutes(10);
        clock.Advance(TimeSpan.FromSeconds(75));
        clock.UtcNow = clock.UtcNow.AddHours(1);
        clock.Offset = TimeSpan.FromHours(9);
        var remaining = TimerDuration.Remaining(deadline, clock.Elapsed);
        Assert.Equal("00:08:45", TimerDuration.Format(remaining));
        var target = TimerDuration.Target(clock, remaining);
        Assert.Equal(clock.Offset, target.Offset);
        Assert.Equal(new DateTime(2026, 12, 21, 1, 54, 22), target.DateTime);
    }

    [Theory]
    [InlineData(86400000, "24:00:00")]
    [InlineData(1001, "00:00:02")]
    [InlineData(1, "00:00:01")]
    [InlineData(0, "00:00:00")]
    [InlineData(-1, "00:00:00")]
    public void DisplayRoundsUpWithoutWrapping(int milliseconds, string expected) =>
        Assert.Equal(expected, TimerDuration.Format(TimerDuration.Remaining(
            TimeSpan.FromMilliseconds(86400000 + milliseconds), TimeSpan.FromDays(1))));
}
