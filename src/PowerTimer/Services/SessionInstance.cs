using System.Security.Principal;

namespace PowerTimer.Services;

public sealed class SessionInstance : IDisposable
{
    private readonly Mutex mutex;
    private readonly EventWaitHandle activation;
    private RegisteredWaitHandle? listener;
    public bool IsFirst { get; }

    public SessionInstance(string name = "PowerTimer")
    {
        using var identity = WindowsIdentity.GetCurrent();
        var key = $@"Local\{name}.{identity.User!.Value}";
        activation = new EventWaitHandle(false, EventResetMode.AutoReset, key + ".Show");
        mutex = new Mutex(true, key, out var first);
        IsFirst = first;
    }

    public void Listen(Action show) =>
        listener = ThreadPool.RegisterWaitForSingleObject(activation, (_, _) => show(), null, Timeout.Infinite, false);

    public bool RequestActivation() => activation.Set();

    public void Dispose()
    {
        listener?.Unregister(null);
        if (IsFirst) mutex.ReleaseMutex();
        mutex.Dispose();
        activation.Dispose();
    }
}
