using System.Windows.Threading;
using Microsoft.Win32;
using PowerTimer.Core;

namespace PowerTimer.Services;

public sealed class PowerMonitor : IDisposable
{
    private readonly TimerCoordinator timer;
    private readonly Dispatcher dispatcher;
    private readonly Action<PowerModeChangedEventHandler> unsubscribe;
    private bool disposed;

    public PowerMonitor(TimerCoordinator timer, Dispatcher dispatcher)
        : this(timer, dispatcher, handler => SystemEvents.PowerModeChanged += handler,
            handler => SystemEvents.PowerModeChanged -= handler) { }

    internal PowerMonitor(TimerCoordinator timer, Dispatcher dispatcher,
        Action<PowerModeChangedEventHandler> subscribe, Action<PowerModeChangedEventHandler> unsubscribe)
    {
        this.timer = timer;
        this.dispatcher = dispatcher;
        this.unsubscribe = unsubscribe;
        subscribe(OnPowerModeChanged);
    }

    private void OnPowerModeChanged(object? sender, PowerModeChangedEventArgs e)
    {
        if (e.Mode is not (PowerModes.Suspend or PowerModes.Resume))
            return;

        dispatcher.BeginInvoke(DispatcherPriority.Send, new Action(async () =>
        {
            if (disposed) return;
            if (e.Mode == PowerModes.Suspend)
                timer.Suspend();
            else
                await timer.ResumeAsync();
        }));
    }

    public void Dispose()
    {
        if (disposed) return;
        disposed = true;
        unsubscribe(OnPowerModeChanged);
    }
}
