using Microsoft.Maui.Hosting;

namespace VehicleServiceTool;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp() =>
        MauiApp.CreateBuilder().UseMauiApp<App>().Build();
}
