using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;
using PowerTimer.Core;

namespace PowerTimer.Windows;

public sealed class WindowsPowerExecutor : IPowerExecutor
{
    private const uint PowerOff = 0x08;
    private const uint Reboot = 0x02;
    private const uint Planned = 0x80000000;
    private const byte FullHiberFile = 2;
    private const uint TokenQuery = 0x0008;
    private const uint TokenAdjustPrivileges = 0x0020;
    private const uint PrivilegeEnabled = 0x0002;
    private static readonly Lock PrivilegeLock = new();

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

        lock (PrivilegeLock)
        {
            if (!LookupPrivilegeValueW(null, "SeShutdownPrivilege", out var privilege) ||
                !OpenProcessToken(GetCurrentProcess(), TokenQuery | TokenAdjustPrivileges, out var token))
                return Failure(Marshal.GetLastPInvokeError());

            using (token)
            {
                var requested = new TokenPrivileges { Count = 1, Luid = privilege, Attributes = PrivilegeEnabled };
                var adjusted = AdjustTokenPrivileges(token, false, in requested, Marshal.SizeOf<TokenPrivileges>(),
                    out var previous, out _);
                var error = Marshal.GetLastPInvokeError();
                if (!adjusted || error != 0)
                    return Failure(error);

                try
                {
                    return RequestWindowsAction(action);
                }
                finally
                {
                    if (previous.Count != 0)
                        AdjustTokenPrivileges(token, false, in previous, 0, IntPtr.Zero, IntPtr.Zero);
                }
            }
        }
    }

    private static ExecutionResult RequestWindowsAction(PowerAction action)
    {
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
        5 or 1300 or 1314 => new(ExecutionStatus.Denied, "Windows menolak akses. Periksa izin daya proses."),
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

    [StructLayout(LayoutKind.Sequential)]
    private struct Luid
    {
        public uint LowPart;
        public int HighPart;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct TokenPrivileges
    {
        public uint Count;
        public Luid Luid;
        public uint Attributes;
    }

    [DllImport("kernel32.dll", ExactSpelling = true)]
    private static extern IntPtr GetCurrentProcess();

    [DllImport("advapi32.dll", ExactSpelling = true, SetLastError = true)]
    private static extern bool OpenProcessToken(IntPtr process, uint access, out SafeAccessTokenHandle token);

    [DllImport("advapi32.dll", ExactSpelling = true, CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern bool LookupPrivilegeValueW(string? system, string name, out Luid luid);

    [DllImport("advapi32.dll", ExactSpelling = true, SetLastError = true)]
    private static extern bool AdjustTokenPrivileges(SafeAccessTokenHandle token, bool disableAll,
        in TokenPrivileges requested, int bufferLength, out TokenPrivileges previous, out int returnLength);

    [DllImport("advapi32.dll", ExactSpelling = true, SetLastError = true)]
    private static extern bool AdjustTokenPrivileges(SafeAccessTokenHandle token, bool disableAll,
        in TokenPrivileges requested, int bufferLength, IntPtr previous, IntPtr returnLength);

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
