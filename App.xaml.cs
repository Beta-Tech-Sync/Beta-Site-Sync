using System.Globalization;

namespace SiteSyncTracker;

public partial class App : Microsoft.Maui.Controls.Application
{
    public App()
    {
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.CurrentCulture;
        CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.CurrentUICulture;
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
