using System.Runtime.InteropServices;
using PowerTimer.Core;

namespace PowerTimer.Services;

public sealed class SystemTimeSource : ITimeSource
{
    // Kedua API menghitung sejak boot dalam satuan 100 ns, termasuk waktu tidur.
    private const int LastWakeTime = 14;

    public TimeSpan Elapsed
    {
        get
        {
            QueryInterruptTime(out var ticks);
            return TimeSpan.FromTicks(ticks);
        }
    }

    public TimeSpan? LastWakeElapsed =>
        CallNtPowerInformation(LastWakeTime, IntPtr.Zero, 0, out var ticks, sizeof(long)) == 0 && ticks > 0
            ? TimeSpan.FromTicks(ticks) : null;

    public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;
    public DateTimeOffset ToLocal(DateTimeOffset utc) => utc.ToLocalTime();

    [DllImport("api-ms-win-core-realtime-l1-1-1.dll", ExactSpelling = true)]
    private static extern void QueryInterruptTime(out long ticks);

    [DllImport("powrprof.dll", ExactSpelling = true)]
    private static extern int CallNtPowerInformation(int level, IntPtr input, int inputLength,
        out long output, int outputLength);
}
