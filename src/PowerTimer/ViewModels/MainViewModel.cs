using System.ComponentModel;
using System.Windows.Input;
using PowerTimer.Core;
using PowerTimer.Services;

namespace PowerTimer.ViewModels;

public sealed record ActionOption(PowerAction Action, string Label, bool IsSupported)
{
    public string ShortLabel => Action == PowerAction.Shutdown ? "Matikan" : MainViewModel.Label(Action);
}

public sealed class MainViewModel : INotifyPropertyChanged
{
    private readonly TimerCoordinator timer;
    private readonly ITimeSource time;
    private string hours = "00", minutes = "30";
    private ActionOption? selected;
    private TimerSnapshot current;
    private readonly SettingsStore? store;
    private readonly Func<string, bool>? confirmStart;
    public Task PendingSave { get; private set; } = Task.CompletedTask;
    public string Notice { get; private set; } = "";
    public void SetNotice(string message)
    {
        Notice = message;
        PropertyChanged?.Invoke(this, new(nameof(Notice)));
    }

    public void Restore(SettingsResult settings)
    {
        var choice = Actions.SingleOrDefault(a => a.Action == settings.Action && a.IsSupported);
        selected = choice;
        Notice = choice == null ? "Pilihan tersimpan tidak tersedia. Pilih tindakan lain." : settings.Warning ?? "";
        SetMinutes(settings.DurationMinutes);
    }

    public MainViewModel(TimerCoordinator timer, ITimeSource time, IPowerExecutor executor,
        SettingsStore? store = null, bool simulation = true, Func<string, bool>? confirmStart = null)
    {
        this.timer = timer;
        this.store = store;
        this.confirmStart = confirmStart;
        IsSimulation = simulation;
        this.time = time;
        current = timer.Snapshot;
        Actions = Enum.GetValues<PowerAction>().Select(a =>
        {
            var supported = executor.Supports(a);
            return new ActionOption(a, Label(a) + (supported ? "" : " (tidak didukung perangkat)"), supported);
        }).ToArray();
        selected = Actions.FirstOrDefault(a => a.IsSupported);
        PresetCommand = new RelayCommand(p => SetMinutes(int.Parse((string)p!)), _ => IsReady);
        StartCommand = new RelayCommand(_ => Start(), _ => IsReady && SelectedAction?.IsSupported == true && Duration > TimeSpan.Zero);
        AddCommand = new RelayCommand(async p => await timer.AddAsync(current.Id, int.Parse((string)p!)),
            p => IsActive && int.TryParse(p as string, out int add) && TimerDuration.CanAdd(current.Remaining, add));
        CancelCommand = new RelayCommand(async _ => await timer.CancelAsync(current.Id), _ => IsActive);
        ResetCommand = new RelayCommand(_ => timer.Reset(), _ => IsTerminal);
        timer.Changed += Update;
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    public ActionOption[] Actions { get; }
    public ActionOption? SelectedAction
    {
        get => selected;
        set
        {
            if (value == null || selected == value) return;
            if (selected == null && value.IsSupported) Notice = "";
            selected = value;
            Refresh();
        }
    }
    public string Hours { get => hours; set { if (hours != value) { hours = value; Refresh(); } } }
    public string Minutes { get => minutes; set { if (minutes != value) { minutes = value; Refresh(); } } }
    public ICommand PresetCommand { get; }
    public ICommand StartCommand { get; }
    public ICommand AddCommand { get; }
    public ICommand CancelCommand { get; }
    public ICommand ResetCommand { get; }
    public bool IsSimulation { get; }
    public string ModeLabel => IsSimulation ? "SIMULASI" : "AKSI NYATA";
    public string ModeHint => IsSimulation ? "Tidak ada perubahan daya pada komputer." :
        "Simpan pekerjaanmu. Tindakan daya nyata bisa menghilangkan perubahan yang belum disimpan.";
    public string TrayHint { get; private set; } = "";
    public void SetTrayAvailable(bool available)
    {
        TrayHint = available ? "Tombol X menyembunyikan jendela ke area notifikasi." : "Ikon tidak tersedia. Biarkan jendela tetap terbuka.";
        PropertyChanged?.Invoke(this, new(nameof(TrayHint)));
    }
    public bool IsReady => current.State == TimerState.Idle;
    public bool IsActive => current.IsActive;
    public bool IsWarning => current.State == TimerState.Warning;
    public bool IsExecuting => current.State == TimerState.Executing;
    public bool IsTerminal => !IsReady && !IsActive && !IsExecuting;
    private TimeSpan Duration => TimerDuration.TryParse(hours, minutes, out var value) ? value : TimeSpan.Zero;
    public int PresetMinutes => (int)Duration.TotalMinutes;
    public string DurationError => Duration != TimeSpan.Zero ? "" :
        int.TryParse(minutes, out int m) && m > 59 ? "Masukkan menit dari 0 sampai 59." :
        "Isi jam dan menit dengan angka. Durasi 1 menit hingga 24 jam.";
    public string Preview => Duration == TimeSpan.Zero || selected?.IsSupported != true ? "" :
        $"{(IsSimulation ? "Simulasi selesai" : Outcome(selected.Action))} {FormatTarget(TimerDuration.Target(time, Duration))}";
    public string StartLabel => selected == null ? "Pilih tindakan" : Duration == TimeSpan.Zero ? "Pilih durasi" :
        IsSimulation ? "Simulasikan timer" : "Mulai timer";
    public string ActionLabel => Label(current.Action);
    public string Remaining => TimerDuration.Format(current.Remaining);
    public string Target => current.TargetLocal is { } target ? FormatTarget(target) : "";
    public string ResultTitle => current.State switch
    {
        TimerState.Cancelled => "Timer dibatalkan",
        TimerState.Missed => "Waktu timer terlewat",
        TimerState.Failed => "Permintaan gagal",
        TimerState.Completed when current.Result?.Status == ExecutionStatus.Simulated => "Simulasi selesai",
        TimerState.Completed => "Permintaan terkirim",
        _ => ""
    };
    public string Message => current.State switch
    {
        TimerState.Warning when !IsSimulation => $"{Outcome(current.Action)} dalam {(int)Math.Ceiling(current.Remaining.TotalSeconds)} detik. Simpan pekerjaanmu.",
        TimerState.Warning => $"Simulasi selesai dalam {(int)Math.Ceiling(current.Remaining.TotalSeconds)} detik. Komputer tetap menyala.",
        TimerState.Executing => IsSimulation ? "Memproses simulasi…" : "Mengirim permintaan ke Windows…",
        TimerState.Completed when current.Result?.Status == ExecutionStatus.Simulated => "Tidak ada tindakan daya yang dijalankan.",
        TimerState.Completed => "Permintaan telah dikirim ke Windows. Periksa respons sistem.",
        TimerState.Failed => current.Result?.Reason ?? "Tindakan tidak dapat dilakukan.",
        TimerState.Missed or TimerState.Cancelled => "Tidak ada tindakan yang dijalankan.",
        _ => ""
    };

    public void RefreshPreview() => PropertyChanged?.Invoke(this, new(nameof(Preview)));

    public static string Label(PowerAction action) => action switch
    {
        PowerAction.Shutdown => "Matikan komputer",
        PowerAction.Restart => "Mulai ulang",
        PowerAction.Sleep => "Tidur",
        PowerAction.Hibernate => "Hibernasi",
        _ => throw new ArgumentOutOfRangeException(nameof(action))
    };

    private static string Outcome(PowerAction action) => action switch
    {
        PowerAction.Shutdown => "Komputer akan dimatikan",
        PowerAction.Restart => "Komputer akan dimulai ulang",
        PowerAction.Sleep => "Komputer akan masuk mode Tidur",
        PowerAction.Hibernate => "Komputer akan masuk mode Hibernasi",
        _ => throw new ArgumentOutOfRangeException(nameof(action))
    };

    private static string Description(TimeSpan value)
    {
        int h = (int)value.TotalHours, m = value.Minutes;
        return h == 0 ? $"{m} menit" : m == 0 ? $"{h} jam" : $"{h} jam {m} menit";
    }

    private string FormatTarget(DateTimeOffset target)
    {
        var days = (target.Date - time.ToLocal(time.UtcNow).Date).Days;
        string day = days switch { 0 => "hari ini", 1 => "besok", _ => target.ToString("dd/MM/yyyy") };
        return $"{day} pukul {target:HH.mm.ss}";
    }

    private void SetMinutes(int value)
    {
        hours = (value / 60).ToString("00");
        minutes = (value % 60).ToString("00");
        Refresh();
    }

    private void Start()
    {
        if (selected is not { IsSupported: true } choice) return;
        var duration = Duration;
        var action = IsSimulation ? $"Simulasi {choice.Label} selesai" : Outcome(choice.Action);
        var description = $"{action} dalam {Description(duration)}.\nPerkiraan selesai {FormatTarget(TimerDuration.Target(time, duration))}.";
        if (!(confirmStart?.Invoke(description) ?? IsSimulation)) return;
        if (!timer.Start(choice.Action, duration)) return;
        SetNotice("");
        if (store != null) PendingSave = SaveAsync(store, timer.Snapshot);
    }

    private async Task SaveAsync(SettingsStore settings, TimerSnapshot started)
    {
        if (!await settings.SaveAsync(started.Action, (int)started.Remaining.TotalMinutes) && timer.Snapshot.Id == started.Id)
            SetNotice("Pilihan ini tidak tersimpan.");
    }

    private void Update(TimerSnapshot snapshot)
    {
        var previous = current;
        current = snapshot;
        if (snapshot.State != previous.State || Remaining != TimerDuration.Format(previous.Remaining)
            || snapshot.TargetLocal?.ToString("s") != previous.TargetLocal?.ToString("s"))
            Refresh();
    }

    private void Refresh()
    {
        PropertyChanged?.Invoke(this, new(null));
        CommandManager.InvalidateRequerySuggested();
    }
}

internal sealed class RelayCommand(Action<object?> execute, Predicate<object?> canExecute) : ICommand
{
    public bool CanExecute(object? parameter) => canExecute(parameter);
    public void Execute(object? parameter)
    {
        if (CanExecute(parameter)) execute(parameter);
    }
    public event EventHandler? CanExecuteChanged
    {
        add => CommandManager.RequerySuggested += value;
        remove => CommandManager.RequerySuggested -= value;
    }
}
