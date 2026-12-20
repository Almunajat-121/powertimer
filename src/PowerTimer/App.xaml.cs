using System.IO;
using System.Windows;
using System.Windows.Threading;
using PowerTimer.Core;
using PowerTimer.Services;
using PowerTimer.ViewModels;
using PowerTimer.Views;

namespace PowerTimer;

public partial class App : Application
{
    private SessionInstance? session;
    private TrayService? tray;
    private PowerMonitor? monitor;

    public static IPowerExecutor SelectExecutor(string[] args)
    {
#if WINDOWS_POWER && !DEBUG
        if (args is ["--real"] && MessageBox.Show(
            "Aktifkan tindakan daya nyata untuk sesi ini? Pekerjaan yang belum disimpan bisa hilang.",
            "PowerTimer · AKSI NYATA", MessageBoxButton.YesNo, MessageBoxImage.Warning,
            MessageBoxResult.No) == MessageBoxResult.Yes)
            return new PowerTimer.Windows.WindowsPowerExecutor();
#endif
        return new SimulationExecutor();
    }

    protected override async void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        try
        {
            session = new SessionInstance();
            if (!session.IsFirst)
            {
                if (!session.RequestActivation())
                    MessageBox.Show("PowerTimer sudah berjalan. Buka melalui area notifikasi.", "PowerTimer");
                Shutdown();
                return;
            }
        }
        catch (Exception error) when (error is UnauthorizedAccessException or WaitHandleCannotBeOpenedException or IOException)
        {
            MessageBox.Show("Sesi PowerTimer tidak dapat diakses. Periksa aplikasi yang sudah berjalan.", "PowerTimer");
            Shutdown();
            return;
        }

        var time = new SystemTimeSource();
        var executor = SelectExecutor(e.Args);
        var timer = new TimerCoordinator(time, executor);
        var dataRoot = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        if (e.Args.Contains("--simulate") && e.Args.Contains("--test-profile"))
            dataRoot = Path.Combine(AppContext.BaseDirectory, "TestResults");
        var store = new SettingsStore(Path.Combine(dataRoot, "PowerTimer", "settings.json"));
        var view = new MainViewModel(timer, time, executor, store, executor is SimulationExecutor);
        view.Restore(await store.LoadAsync());
        var window = new MainWindow { DataContext = view };
        MainWindow = window;
        monitor = new PowerMonitor(timer, Dispatcher);
        var pulse = new DispatcherTimer();
        pulse.Tick += async (_, _) =>
        {
            var snapshot = timer.Snapshot;
            if (snapshot.IsActive) await timer.TickAsync(snapshot.Id);
            else if (view.IsReady) view.RefreshPreview();
        };
        void Schedule(TimerSnapshot snapshot)
        {
            var interval = TimeSpan.FromMilliseconds(snapshot.IsActive ? 250 : 1000);
            if (pulse.Interval != interval) pulse.Interval = interval;
            pulse.IsEnabled = snapshot.IsActive || snapshot.State == TimerState.Idle;
        }
        timer.Changed += Schedule;

        ExitDialog? dialog = null;
        bool closing = false;
        void Open()
        {
            if (closing) return;
            if (dialog != null) { dialog.Activate(); return; }
            window.Show();
            if (window.WindowState == WindowState.Minimized) window.WindowState = WindowState.Normal;
            window.Activate();
        }

        bool ConfirmExit()
        {
            dialog = new ExitDialog();
            if (window.IsVisible) dialog.Owner = window;
            else dialog.WindowStartupLocation = WindowStartupLocation.CenterScreen;
            try { return dialog.ShowDialog() == true; }
            finally
            {
                dialog = null;
                if (tray?.IsAvailable == false && !window.IsVisible) Open();
            }
        }

        async void RequestExit()
        {
            if (closing || dialog != null) return;
            if (!await ExitPolicy.CanExitAsync(timer, ConfirmExit)) return;
            closing = true;
            window.IsEnabled = false;
            await view.PendingSave;
            window.Close();
        }

        tray = new TrayService(timer, view, Open, RequestExit);
        view.SetTrayAvailable(tray.IsAvailable);
        tray.Failed += () =>
        {
            view.SetTrayAvailable(false);
            Open();
        };
        session.Listen(() => Dispatcher.InvokeAsync(Open));
        window.Closing += (_, args) =>
        {
            if (closing) return;
            args.Cancel = true;
            if (view.IsActive && tray.IsAvailable) window.Hide();
            else if (!view.IsExecuting) Dispatcher.InvokeAsync(RequestExit);
        };
        window.Closed += (_, _) => pulse.Stop();
        window.Show();
        Schedule(timer.Snapshot);
    }

    protected override void OnExit(ExitEventArgs e)
    {
        monitor?.Dispose();
        tray?.Dispose();
        session?.Dispose();
        base.OnExit(e);
    }
}
