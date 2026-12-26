using System.Windows;

namespace PowerTimer.Views;

public partial class StartConfirmationDialog : Window
{
    internal StartConfirmationDialog(string description, bool isSimulation, ThemeChoice theme)
    {
        InitializeComponent();
        Title = isSimulation ? "Mulai simulasi?" : "Mulai timer?";
        Description.Text = description;
        Notice.Text = isSimulation
            ? "Simulasi tidak mengubah daya komputer."
            : "Simpan pekerjaan sebelum waktu habis.";
        StartButton.Content = isSimulation ? "Mulai simulasi" : "Mulai timer";

        WindowTheme.Apply(this, theme, SystemParameters.HighContrast);
    }

    private void ConfirmStart(object sender, RoutedEventArgs e) => DialogResult = true;
}
