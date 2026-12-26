using System.ComponentModel;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using PowerTimer.ViewModels;

namespace PowerTimer;

public partial class MainWindow : Window
{
    internal ThemeChoice Theme { get; private set; }
    internal event Action<ThemeChoice>? ThemeChanged;
    private (bool Ready, bool Active, bool Warning, bool Terminal, bool Executing)? _previous;

    public MainWindow()
    {
        InitializeComponent();
        MaxHeight = SystemParameters.WorkArea.Height;
        SizeChanged += (_, _) => Layout.Margin = ActualHeight < 520 ? new Thickness(16, 6, 16, 6) : new Thickness(24, 20, 24, 20);
        SelectTheme(ThemeChoice.System);
        Loaded += (_, _) => Microsoft.Win32.SystemEvents.UserPreferenceChanged += PreferencesChanged;
        SystemParameters.StaticPropertyChanged += SystemChanged;
        DataContextChanged += (_, e) =>
        {
            if (e.OldValue is MainViewModel old) old.PropertyChanged -= ViewStateChanged;
            if (e.NewValue is MainViewModel current) current.PropertyChanged += ViewStateChanged;
        };
        Loaded += (_, _) => RefreshFocus();
        IsVisibleChanged += (_, _) =>
        {
            if (!IsVisible) _previous = null;
            else if (IsLoaded) RefreshFocus();
        };
        Closed += (_, _) =>
        {
            SystemParameters.StaticPropertyChanged -= SystemChanged;
            Microsoft.Win32.SystemEvents.UserPreferenceChanged -= PreferencesChanged;
            if (DataContext is MainViewModel current) current.PropertyChanged -= ViewStateChanged;
        };
    }

    private void CloseWindow(object sender, RoutedEventArgs e) => Close();

    private void MinimizeWindow(object sender, RoutedEventArgs e) => WindowState = WindowState.Minimized;

    private void SelectDuration(object sender, KeyboardFocusChangedEventArgs e)
    {
        var field = (TextBox)sender;
        field.Dispatcher.InvokeAsync(() => field.SelectAll(), DispatcherPriority.Input);
    }

    private void ViewStateChanged(object? sender, PropertyChangedEventArgs args)
    {
        if (IsLoaded) RefreshFocus();
    }

    private void RefreshFocus()
    {
        if (!IsVisible || DataContext is not MainViewModel view) return;
        var state = (view.IsReady, view.IsActive, view.IsWarning, view.IsTerminal, view.IsExecuting);
        if (_previous == state) return;
        var prior = _previous;
        _previous = state;
        Dispatcher.InvokeAsync(() =>
        {
            if (_previous != state || !IsVisible) return;
            if (IsActive)
            {
                if (view.IsReady)
                {
                    if (view.SelectedAction != null && Actions.ItemContainerGenerator.ContainerFromItem(view.SelectedAction) is UIElement item)
                        item.Focus();
                    else Actions.Focus();
                }
                if (view.IsActive && prior?.Active != true) Remaining.Focus();
                if (view.IsTerminal) Reset.Focus();
            }
            var text = view.IsReady ? view.ModeLabel
                : view.IsTerminal ? $"{view.ResultTitle}. {view.Message}"
                : view.IsExecuting || view.IsWarning ? view.Message
                : $"{view.ModeLabel}. {view.ActionLabel}. {view.Target}";
            UIElementAutomationPeer.CreatePeerForElement(this)?.RaiseNotificationEvent(
                AutomationNotificationKind.Other, AutomationNotificationProcessing.MostRecent, text, "TimerStatus");
        }, DispatcherPriority.ContextIdle);
    }

    private void ReadRemaining(object sender, KeyEventArgs e)
    {
        if (e.Key is not (Key.Enter or Key.Space) || Keyboard.Modifiers != ModifierKeys.None) return;
        e.Handled = true;
        if (e.IsRepeat || DataContext is not MainViewModel { IsActive: true } view) return;
        UIElementAutomationPeer.CreatePeerForElement(Remaining)?.RaiseNotificationEvent(
            AutomationNotificationKind.Other, AutomationNotificationProcessing.MostRecent,
            $"Sisa waktu {view.Remaining}", "RemainingTime");
    }

    private void SystemChanged(object? sender, PropertyChangedEventArgs args)
    {
        if (args.PropertyName == nameof(SystemParameters.HighContrast)) ApplyContrast(SystemParameters.HighContrast);
    }

    private void PreferencesChanged(object sender, Microsoft.Win32.UserPreferenceChangedEventArgs args)
    {
        Dispatcher.InvokeAsync(() =>
        {
            if (Theme == ThemeChoice.System) ApplyContrast(SystemParameters.HighContrast);
        });
    }

    internal void ApplyContrast(bool highContrast) => WindowTheme.Apply(this, Theme, highContrast);

    private void CycleTheme(object sender, RoutedEventArgs args)
    {
        SelectTheme(Theme switch
        {
            ThemeChoice.System => ThemeChoice.Light,
            ThemeChoice.Light => ThemeChoice.Dark,
            _ => ThemeChoice.System
        });
        ThemeChanged?.Invoke(Theme);
    }

    internal void SelectTheme(ThemeChoice choice)
    {
        Theme = choice;
        ApplyContrast(SystemParameters.HighContrast);
        var (icon, hint) = choice switch
        {
            ThemeChoice.Light => ("\uE706", "Tema terang. Beralih ke gelap"),
            ThemeChoice.Dark => ("\uE708", "Tema gelap. Ikuti sistem"),
            _ => ("\uE7F4", "Tema sistem. Beralih ke terang")
        };
        ThemeButton.Content = icon;
        ThemeButton.ToolTip = hint;
        AutomationProperties.SetName(ThemeButton, hint);
    }
}
