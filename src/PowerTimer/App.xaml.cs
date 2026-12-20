using System.Windows;
using PowerTimer.Core;
using PowerTimer.Services;

namespace PowerTimer;

public partial class App : Application
{
    public static IPowerExecutor SelectExecutor(string[] args) => new SimulationExecutor();

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        new MainWindow { DataContext = SelectExecutor(e.Args) }.Show();
    }
}
