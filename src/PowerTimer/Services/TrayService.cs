using System.Drawing;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using PowerTimer.Core;
using PowerTimer.ViewModels;

[assembly: InternalsVisibleTo("PowerTimer.Tests")]

namespace PowerTimer.Services;

internal sealed record TrayState(string Status, string Target, bool Active, bool Executing,
    bool Add5, bool Add15, bool Add30);

internal interface ITraySurface : IDisposable
{
    void Display(TrayState state);
    event Action<string>? Extend;
    event Action? Cancel;
    void Notify(string title, string body, Action clicked);
    void Dismiss();
}

public sealed class TrayService : IDisposable
{
    private readonly TimerCoordinator timer;
    private readonly MainViewModel view;
    private readonly Action open;
    private ITraySurface? surface;
    private TrayState? previous;
    private (Guid Id, int Phase)? warning;

    public bool IsAvailable => surface != null;
    public event Action? Failed;

    public TrayService(TimerCoordinator timer, MainViewModel view, Action open, Action exit)
        : this(timer, view, open, () => new WindowsTray(open, exit)) { }

    internal TrayService(TimerCoordinator timer, MainViewModel view, Action open, Func<ITraySurface> create)
    {
        this.timer = timer;
        this.view = view;
        this.open = open;
        try { surface = create(); }
        catch (Exception ex) when (IsShellError(ex)) { return; }

        surface.Extend += Extend;
        surface.Cancel += Cancel;
        timer.Changed += Update;
        Update(timer.Snapshot);
    }

    private void Extend(string minutes) => view.AddCommand.Execute(minutes);
    private void Cancel() => view.CancelCommand.Execute(null);

    private static bool IsShellError(Exception ex) =>
        ex is ExternalException or InvalidOperationException or ArgumentException;

    private void Update(TimerSnapshot snapshot)
    {
        if (surface == null) return;
        var key = (snapshot.Id, snapshot.WarningPhase);
        bool warn = snapshot.State == TimerState.Warning;
        try
        {
            if (warning != null && (!warn || warning != key))
            {
                warning = null;
                previous = null;
                surface.Dismiss();
            }

            var label = snapshot.IsActive ? $"{view.ActionLabel} · {view.Remaining}"
                : view.IsReady ? "Siap" : view.IsExecuting ? view.Message : view.ResultTitle;
            var state = new TrayState($"{view.ModeLabel} · {label}", view.Target, snapshot.IsActive,
                view.IsExecuting, view.AddCommand.CanExecute("5"), view.AddCommand.CanExecute("15"),
                view.AddCommand.CanExecute("30"));
            if (previous != state)
            {
                surface.Display(state);
                previous = state;
            }
            if (!warn || warning == key) return;
            warning = key;
            try
            {
                surface.Notify($"PowerTimer · {view.ModeLabel}", $"{view.ActionLabel} · {view.Target}",
                    () => { if (warning == key && IsAvailable) open(); });
            }
            catch (Exception ex) when (IsShellError(ex))
            {
                // Pertahankan ikon dan peringatan di jendela jika balon gagal.
            }
        }
        catch (Exception ex) when (IsShellError(ex))
        {
            Dispose();
            Failed?.Invoke();
        }
    }

    public void Dispose()
    {
        timer.Changed -= Update;
        var icon = surface;
        surface = null;
        warning = null;
        if (icon == null) return;
        icon.Extend -= Extend;
        icon.Cancel -= Cancel;
        icon.Dispose();
    }
}

internal sealed class WindowsTray : ITraySurface
{
    private readonly ContextMenuStrip menu = new();
    private readonly ToolStripMenuItem status = new() { Enabled = false };
    private readonly ToolStripMenuItem target = new() { Enabled = false };
    private readonly ToolStripMenuItem add = new("Tambah waktu");
    private readonly ToolStripMenuItem cancel;
    private readonly ToolStripMenuItem quit;
    private readonly Action open;
    private readonly Icon applicationIcon;
    private NotifyIcon icon;

    public event Action<string>? Extend;
    public event Action? Cancel;

    public WindowsTray(Action open, Action exit)
    {
        this.open = open;
        var iconResource = new Uri("pack://application:,,,/PowerTimer;component/Assets/PowerTimer.ico");
        using (var stream = System.Windows.Application.GetResourceStream(iconResource).Stream)
            applicationIcon = new Icon(stream, SystemInformation.SmallIconSize);
        menu.Items.Add("Buka PowerTimer", null, (_, _) => open());
        menu.Items.Add(status);
        menu.Items.Add(target);
        menu.Items.Add(new ToolStripSeparator());
        foreach (string minutes in new[] { "5", "15", "30" })
            add.DropDownItems.Add($"+{minutes} menit", null, (_, _) => Extend?.Invoke(minutes));
        menu.Items.Add(add);
        cancel = new("Batalkan timer", null, (_, _) => Cancel?.Invoke());
        menu.Items.Add(cancel);
        menu.Items.Add(new ToolStripSeparator());
        quit = new("Keluar", null, (_, _) => exit());
        menu.Items.Add(quit);
        icon = CreateIcon();
    }

    private NotifyIcon CreateIcon()
    {
        var result = new NotifyIcon { ContextMenuStrip = menu, Icon = applicationIcon };
        result.MouseClick += (_, e) => { if (e.Button == MouseButtons.Left) open(); };
        return result;
    }

    public void Display(TrayState state)
    {
        status.Text = icon.Text = state.Status;
        target.Text = state.Target;
        target.Available = state.Active;
        cancel.Enabled = state.Active;
        quit.Enabled = !state.Executing;
        add.Enabled = state.Add5;
        add.DropDownItems[0].Enabled = state.Add5;
        add.DropDownItems[1].Enabled = state.Add15;
        add.DropDownItems[2].Enabled = state.Add30;
        icon.Visible = true;
    }

    public void Notify(string title, string body, Action clicked)
    {
        icon.BalloonTipClicked += (_, _) => clicked();
        icon.ShowBalloonTip(10000, title, body, ToolTipIcon.Warning);
    }

    public void Dismiss()
    {
        // NotifyIcon tidak menyertakan ID peringatan pada callback balon.
        icon.Visible = false;
        icon.Dispose();
        icon = CreateIcon();
    }

    public void Dispose()
    {
        icon.Visible = false;
        icon.Dispose();
        applicationIcon.Dispose();
        menu.Dispose();
    }
}
