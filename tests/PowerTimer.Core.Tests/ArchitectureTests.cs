namespace PowerTimer.Core.Tests;

public class ArchitectureTests
{
    [Fact]
    public void CoreIsIndependentOfDesktopInfrastructure()
    {
        var references = typeof(PowerAction).Assembly.GetReferencedAssemblies();
        Assert.DoesNotContain(references, r => r.Name is "PresentationFramework" or "System.Windows.Forms" or "PowerTimer.Windows" or "PowerTimer");
    }
}
