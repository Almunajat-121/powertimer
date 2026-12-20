using System.Windows;

namespace PowerTimer.Views;

public partial class ExitDialog : Window
{
    public ExitDialog() => InitializeComponent();

    private void ConfirmExit(object sender, RoutedEventArgs e) => DialogResult = true;
}
