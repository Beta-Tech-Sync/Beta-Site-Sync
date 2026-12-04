using Microsoft.Maui;
using Microsoft.Maui.Controls;

namespace VehicleServiceTool;

public sealed class App : Application
{
    protected override Window CreateWindow(IActivationState? activationState) =>
        new(new ContentPage { Title = "Vehicle Service Tool" })
        {
            Title = "Vehicle Service Tool"
        };
}
