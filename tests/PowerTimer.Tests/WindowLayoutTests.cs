using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Media;
using PowerTimer.Core;
using PowerTimer.Services;
using PowerTimer.ViewModels;

namespace PowerTimer.Tests;

public class WindowLayoutTests
{
    [Theory]
    [InlineData(1.0)]
    [InlineData(1.25)]
    [InlineData(1.5)]
    [InlineData(2.0)]
    public async Task CompactAndNormalLayoutsKeepTimerAndCancellationVisible(double scale)
    {
        var completion = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var thread = new Thread(() =>
        {
            try
            {
                var clock = new SystemTimeSource();
                var simulation = new SimulationExecutor();
                var timer = new TimerCoordinator(clock, simulation);
                var view = new MainViewModel(timer, clock, simulation);
                var window = new MainWindow { DataContext = view };
                Assert.NotNull(window.Icon);
                Assert.Single(Children((FrameworkElement)window.Content).OfType<Views.PowerLogo>());
                window.SelectTheme(ThemeChoice.Light);
                window.ApplyContrast(false);
                var light = window.Background;
                window.SelectTheme(ThemeChoice.Dark);
                window.ApplyContrast(false);
                Assert.NotEqual(light, window.Background);
                window.SelectTheme(ThemeChoice.System);

                foreach (int width in new[] { 400, 340 })
                {
                    view.Hours = "24";
                    view.Minutes = "00";
                    var content = Assert.IsType<DockPanel>(window.Content);
                    var header = Assert.IsType<Border>(content.Children[0]);
                    Assert.Equal(new Thickness(0, 0, 0, 1), header.BorderThickness);
                    content.Measure(new Size(width, 540));
                    content.Arrange(new Rect(0, 0, width, 540));
                    content.UpdateLayout();
                    VisualTreeHelper.SetRootDpi(content, new DpiScale(scale, scale));
                    content.UpdateLayout();
                    var actions = Assert.IsType<ListBox>(window.FindName("Actions"));
                    var start = Assert.IsType<Button>(window.FindName("Start"));
                    var bottom = start.TranslatePoint(new Point(0, start.ActualHeight), content).Y;
                    Assert.InRange(540 - bottom, 19, 21);
                    var action = Assert.Single(Children(actions).OfType<TextBlock>(),
                        t => t.Text == "Matikan" && t.ActualWidth > 0);
                    Assert.Equal(TextWrapping.Wrap, action.TextWrapping);
                    view.StartCommand.Execute(null);
                    content.Measure(new Size(width, 540));
                    content.Arrange(new Rect(0, 0, width, 540));
                    content.UpdateLayout();
                    var controls = Children(content).ToList();
                    var remaining = Assert.Single(controls.OfType<TextBlock>(),
                        t => t.Name == "Remaining");
                    Assert.Equal("24:00:00", remaining.Text);
                    var focusFrame = Assert.IsType<Border>(VisualTreeHelper.GetParent(remaining));
                    Assert.Equal(new Thickness(2), focusFrame.BorderThickness);
                    Assert.Null(focusFrame.BorderBrush);
                    Assert.Same(window.Resources["KeyboardFocus"], remaining.FocusVisualStyle);
                    Assert.True(remaining.Focusable);
                    var peer = new TextBlockAutomationPeer(remaining);
                    var name = peer.GetName();
                    Assert.Contains("Enter", name);
                    Assert.Contains("Space", name);
                    remaining.SetCurrentValue(TextBlock.TextProperty, "23:59:59");
                    Assert.Equal(name, peer.GetName());
                    Assert.Equal(scale, VisualTreeHelper.GetDpi(remaining).DpiScaleX);
                    Assert.True(remaining.ActualWidth > 0);
                    var right = remaining.TranslatePoint(new Point(remaining.ActualWidth, 0), content);
                    Assert.InRange(right.X, 1, width);
                    var cancel = Assert.Single(controls.OfType<Button>(),
                        b => b.Name == "Cancel");
                    Assert.True(cancel.ActualHeight >= 40);
                    Assert.True(cancel.Focusable);
                    Assert.True(cancel.TranslatePoint(new Point(0, cancel.ActualHeight), content).Y <= 540);
                    var add = Assert.IsType<Button>(window.FindName("Add5"));
                    var original = add.BorderBrush;
                    window.ApplyContrast(true);
                    content.UpdateLayout();
                    Assert.Equal(SystemColors.WindowTextBrush, add.BorderBrush);
                    Assert.NotEqual(add.Background, add.BorderBrush);
                    window.ApplyContrast(SystemParameters.HighContrast);
                    Assert.Equal(original, add.BorderBrush);
                    view.CancelCommand.Execute(null);
                    view.ResetCommand.Execute(null);
                }
                window.Close();
                completion.SetResult();
            }
            catch (Exception error)
            {
                completion.SetException(error);
            }
        }) { IsBackground = true };
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        await completion.Task.WaitAsync(TimeSpan.FromSeconds(15));
    }

    private static IEnumerable<DependencyObject> Children(DependencyObject parent)
    {
        for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
        {
            var child = VisualTreeHelper.GetChild(parent, i);
            yield return child;
            foreach (var item in Children(child)) yield return item;
        }
    }
}
