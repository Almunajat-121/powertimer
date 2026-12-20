using System.Globalization;

namespace PowerTimer.Core;

public static class TimerDuration
{
    public static bool TryParse(string? hours, string? minutes, out TimeSpan duration)
    {
        duration = TimeSpan.Zero;
        if (!TryNumber(hours, out int h) || !TryNumber(minutes, out int m)
            || h > 24 || m > 59 || h * 60 + m is < 1 or > 1440)
            return false;

        duration = new TimeSpan(h, m, 0);
        return true;
    }

    private static bool TryNumber(string? text, out int number)
    {
        number = 0;
        return !string.IsNullOrEmpty(text) && text.All(char.IsAsciiDigit)
            && int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out number);
    }

    public static TimeSpan Remaining(TimeSpan deadline, TimeSpan elapsed) =>
        deadline > elapsed ? deadline - elapsed : TimeSpan.Zero;

    public static bool CanAdd(TimeSpan remaining, int minutes) =>
        minutes is 5 or 15 or 30 && remaining > TimeSpan.Zero
        && remaining <= TimeSpan.FromMinutes(1440 - minutes);

    public static DateTimeOffset Target(ITimeSource time, TimeSpan remaining) =>
        time.ToLocal(time.UtcNow + remaining);

    public static string Format(TimeSpan remaining)
    {
        var seconds = Math.Max(0, (long)Math.Ceiling(remaining.TotalSeconds));
        return FormattableString.Invariant($"{seconds / 3600:00}:{seconds / 60 % 60:00}:{seconds % 60:00}");
    }
}
