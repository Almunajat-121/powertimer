using PowerTimer.Core;
using PowerTimer.ViewModels;

namespace PowerTimer.Tests;

public class MainViewModelTests
{
    private sealed class Clock : ITimeSource
    {
        public TimeSpan Elapsed { get; set; }
        public DateTimeOffset UtcNow => new DateTimeOffset(2026, 12, 20, 23, 44, 22, TimeSpan.Zero) + Elapsed;
        public DateTimeOffset ToLocal(DateTimeOffset utc) => utc;
    }

    private sealed class Fake(ExecutionStatus status) : IPowerExecutor
    {
        public bool HibernateAvailable { get; set; }
        public int Calls { get; private set; }
        public bool Supports(PowerAction action) => action != PowerAction.Hibernate || HibernateAvailable;
        public Task<ExecutionResult> ExecuteAsync(Guid timerId, PowerAction action)
        {
            Calls++;
            return Task.FromResult(new ExecutionResult(status));
        }
    }

    [Fact]
    public async Task LostHibernateSupportFailsWithoutSubstitution()
    {
        var clock = new Clock();
        var executor = new Fake(ExecutionStatus.Requested) { HibernateAvailable = true };
        var timer = new TimerCoordinator(clock, executor);
        var view = new MainViewModel(timer, clock, executor, simulation: false, confirmStart: _ => true);
        view.Restore(new Services.SettingsResult(PowerAction.Hibernate, 1));
        view.StartCommand.Execute(null);
        Assert.Equal("AKSI NYATA", view.ModeLabel);
        Assert.Contains("Hibernasi", view.Message);
        executor.HibernateAvailable = false;
        clock.Elapsed = TimeSpan.FromMinutes(1);
        await timer.TickAsync(timer.Snapshot.Id);
        Assert.Equal(TimerState.Failed, timer.Snapshot.State);
        Assert.Equal(ExecutionStatus.Unsupported, timer.Snapshot.Result?.Status);
        Assert.Equal(0, executor.Calls);
        Assert.Contains("tidak tersedia", view.Message);
    }

    [Theory]
    [InlineData(PowerAction.Shutdown, "dimatikan")]
    [InlineData(PowerAction.Restart, "dimulai ulang")]
    [InlineData(PowerAction.Sleep, "Tidur")]
    [InlineData(PowerAction.Hibernate, "Hibernasi")]
    public void ConfirmationPrecedesCountdownAndUsesSelectedAction(PowerAction action, string phrase)
    {
        var clock = new Clock();
        var executor = new Fake(ExecutionStatus.Simulated) { HibernateAvailable = true };
        var timer = new TimerCoordinator(clock, executor);
        bool accepted = false;
        var view = new MainViewModel(timer, clock, executor, simulation: false, confirmStart: message =>
        {
            Assert.Equal(TimerState.Idle, timer.Snapshot.State);
            Assert.Contains(phrase, message);
            Assert.Contains("1 jam 30 menit", message);
            Assert.Contains("besok pukul 01.14.22", message);
            return accepted;
        });
        view.Restore(new Services.SettingsResult(action, 90));
        view.StartCommand.Execute(null);
        Assert.True(view.IsReady);
        accepted = true;
        view.StartCommand.Execute(null);
        Assert.True(view.IsActive);
        Assert.Equal(action, timer.Snapshot.Action);
        Assert.Equal(TimeSpan.FromMinutes(90), timer.Snapshot.Remaining);
        Assert.Equal(0, executor.Calls);
    }

    [Fact]
    public void MissingConfirmationBlocksRealMode()
    {
        var clock = new Clock();
        var executor = new Fake(ExecutionStatus.Simulated);
        var view = new MainViewModel(new TimerCoordinator(clock, executor), clock, executor, simulation: false);
        view.StartCommand.Execute(null);
        Assert.True(view.IsReady);
    }

    [Theory]
    [InlineData(ExecutionStatus.Simulated, "Simulasi selesai")]
    [InlineData(ExecutionStatus.Requested, "Permintaan terkirim")]
    public async Task DisplaySeparatesRequestsFromSimulation(ExecutionStatus result, string title)
    {
        var clock = new Clock();
        var executor = new Fake(result);
        var timer = new TimerCoordinator(clock, executor);
        var view = new MainViewModel(timer, clock, executor);
        view.PresetCommand.Execute("120");
        Assert.True(view.IsReady);
        Assert.Contains("besok pukul 01.44.22", view.Preview);
        view.StartCommand.Execute(null);
        clock.Elapsed = TimeSpan.FromMinutes(30);
        view.AddCommand.Execute("15");
        Assert.Equal("01:45:00", view.Remaining);
        clock.Elapsed = TimeSpan.FromMinutes(134);
        await timer.TickAsync(timer.Snapshot.Id);
        Assert.True(view.IsWarning);
        clock.Elapsed += TimeSpan.FromMinutes(1);
        await timer.TickAsync(timer.Snapshot.Id);
        Assert.Equal(title, view.ResultTitle);
        Assert.Equal(result == ExecutionStatus.Simulated, view.Message.Contains("Tidak ada tindakan"));
        Assert.False(view.CancelCommand.CanExecute(null));
    }

    [Fact]
    public void MissingSavedActionRequiresANewExplicitSelection()
    {
        var clock = new Clock();
        var executor = new Fake(ExecutionStatus.Simulated);
        var timer = new TimerCoordinator(clock, executor);
        var view = new MainViewModel(timer, clock, executor);
        view.Restore(new Services.SettingsResult(PowerAction.Hibernate, 90));
        Assert.Null(view.SelectedAction);
        Assert.False(view.StartCommand.CanExecute(null));
        view.StartCommand.Execute(null);
        Assert.True(view.IsReady);
        Assert.Equal(90, view.PresetMinutes);
        view.SelectedAction = view.Actions.Single(a => a.Action == PowerAction.Sleep);
        Assert.True(view.StartCommand.CanExecute(null));
        view.StartCommand.Execute(null);
        Assert.Equal(PowerAction.Sleep, timer.Snapshot.Action);
    }

    [Fact]
    public void RejectsInvalidDurationAndUnsupportedChoice()
    {
        var clock = new Clock();
        var executor = new Fake(ExecutionStatus.Simulated);
        var view = new MainViewModel(new TimerCoordinator(clock, executor), clock, executor);
        view.Minutes = "60";
        Assert.NotEmpty(view.DurationError);
        Assert.False(view.StartCommand.CanExecute(null));
        view.PresetCommand.Execute("15");
        Assert.True(view.StartCommand.CanExecute(null));
        view.SelectedAction = view.Actions.Single(a => a.Action == PowerAction.Hibernate);
        Assert.False(view.StartCommand.CanExecute(null));
    }
}
