using System.Net.Mime;

namespace SiteSyncTracker;

public partial class App : MediaTypeNames.Application
{
    public App()
    {
        InitializeComponent();
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(new AppShell());
    }
}

public class AppImpl : App
{
}