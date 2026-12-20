using System.Runtime.InteropServices;
using PowerTimer.Core;

namespace PowerTimer.Windows;

public sealed class WindowsPowerExecutor : IPowerExecutor
{
    private const uint PowerOff = 0x08;
    private const uint Reboot = 0x02;
    private const uint Planned = 0x80000000;
    private const byte FullHiberFile = 2;

    public bool Supports(PowerAction action) => CheckSupport(action) is null;

    public Task<ExecutionResult> ExecuteAsync(Guid timerId, PowerAction action) =>
        Task.Run(() => Request(action));

    private static ExecutionResult? CheckSupport(PowerAction action)
    {
        if (!GetPwrCapabilities(out var caps))
            return Failure(Marshal.GetLastPInvokeError());

        var supported = action switch
        {
            PowerAction.Shutdown => caps.SystemS5 != 0,
            PowerAction.Restart => true,
            PowerAction.Sleep => caps.SystemS1 != 0 || caps.SystemS2 != 0 || caps.SystemS3 != 0 || caps.AoAc != 0,
            PowerAction.Hibernate => caps.SystemS4 != 0 && caps.HiberFilePresent != 0
                && caps.HiberFileType == FullHiberFile,
            _ => false
        };

        return supported ? null : new ExecutionResult(ExecutionStatus.Unsupported,
            "Tindakan ini tidak didukung oleh perangkat.");
    }

    private static ExecutionResult Request(PowerAction action)
    {
        if (CheckSupport(action) is { } failure)
            return failure;

        var accepted = action switch
        {
            PowerAction.Shutdown => ExitWindowsEx(PowerOff, Planned),
            PowerAction.Restart => ExitWindowsEx(Reboot, Planned),
            PowerAction.Sleep => SetSuspendState(false, false, false),
            PowerAction.Hibernate => SetSuspendState(true, false, false),
            _ => throw new ArgumentOutOfRangeException(nameof(action))
        };

        return accepted ? new ExecutionResult(ExecutionStatus.Requested)
            : Failure(Marshal.GetLastPInvokeError());
    }

    private static ExecutionResult Failure(int error) => error switch
    {
        5 or 1314 => new(ExecutionStatus.Denied, "Windows menolak akses. Periksa izin daya proses."),
        50 or 120 => new(ExecutionStatus.Unsupported, "Windows tidak mendukung tindakan ini."),
        _ => new(ExecutionStatus.Failed, $"Permintaan daya gagal (kode Windows {error}).")
    };

    // SYSTEM_POWER_CAPABILITIES pada Windows 10+ (winnt.h). Ukuran mencakup bidang yang tidak dibaca.
    [StructLayout(LayoutKind.Explicit, Size = 76)]
    private struct PowerCapabilities
    {
        [FieldOffset(3)] public byte SystemS1;
        [FieldOffset(4)] public byte SystemS2;
        [FieldOffset(5)] public byte SystemS3;
        [FieldOffset(6)] public byte SystemS4;
        [FieldOffset(7)] public byte SystemS5;
        [FieldOffset(8)] public byte HiberFilePresent;
        [FieldOffset(20)] public byte AoAc;
        [FieldOffset(22)] public byte HiberFileType;
    }

    [DllImport("powrprof.dll", ExactSpelling = true, SetLastError = true)]
    [return: MarshalAs(UnmanagedType.U1)]
    private static extern bool GetPwrCapabilities(out PowerCapabilities capabilities);

    [DllImport("user32.dll", ExactSpelling = true, SetLastError = true)]
    private static extern bool ExitWindowsEx(uint flags, uint reason);

    [DllImport("powrprof.dll", ExactSpelling = true, SetLastError = true)]
    [return: MarshalAs(UnmanagedType.U1)]
    private static extern bool SetSuspendState([MarshalAs(UnmanagedType.U1)] bool hibernate,
        [MarshalAs(UnmanagedType.U1)] bool force, [MarshalAs(UnmanagedType.U1)] bool disableWakeEvents);
}
