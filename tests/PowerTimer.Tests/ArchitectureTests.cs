namespace PowerTimer.Tests;

public class ArchitectureTests
{
    [Fact]
    public void TestHostHasNoWindowsPowerAdapter()
    {
        Assert.False(System.IO.File.Exists(System.IO.Path.Combine(AppContext.BaseDirectory, "PowerTimer.Windows.dll")));
    }
}
