using System.ComponentModel;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Automation.Peers;
using System.Windows.Input;
using System.Windows.Threading;
using PowerTimer.ViewModels;

namespace PowerTimer;

public partial class MainWindow : Window
{
    private readonly Dictionary<object, object> _palette = new();
    private (bool Ready, bool Active, bool Warning, bool Terminal, bool Executing)? _previous;

    public MainWindow()
    {
        InitializeComponent();
        MaxHeight = SystemParameters.WorkArea.Height;
        SizeChanged += (_, _) => Layout.Margin = ActualHeight < 360 ? new Thickness(16, 6, 16, 6) : new Thickness(24);
        ApplyContrast(SystemParameters.HighContrast);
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
            if (DataContext is MainViewModel current) current.PropertyChanged -= ViewStateChanged;
        };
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

    internal void ApplyContrast(bool highContrast)
    {
        if (!highContrast)
        {
            foreach (var pair in _palette) Resources[pair.Key] = pair.Value;
            return;
        }
        foreach (var key in new[] { "CanvasBrush", "Panel", "ControlBorder", "Ink", "Muted", "Accent", "OnAccent", "Warning", "Error", "Focus" })
        {
            _palette.TryAdd(key, Resources[key]);
            Resources[key] = key switch
            {
                "CanvasBrush" or "Panel" => SystemColors.WindowBrush,
                "Accent" => SystemColors.HighlightBrush,
                "OnAccent" => SystemColors.HighlightTextBrush,
                _ => SystemColors.WindowTextBrush
            };
        }
    }
}
