using SiteSyncTracker.Services;
using SiteSyncTracker.Views;

namespace SiteSyncTracker;

public partial class MainPage : ContentPage
{
    private const string TravelStartKey = "work_travel_start";
    private const string TravelDestinationKey = "work_travel_destination";
    private readonly InventoryService _inventoryService;

    public MainPage(InventoryService? inventoryService = null)
    {
        InitializeComponent();
        TravelStart.Text = Preferences.Default.Get(TravelStartKey, string.Empty);
        TravelDestination.Text = Preferences.Default.Get(TravelDestinationKey, string.Empty);
        _inventoryService = inventoryService
            ?? IPlatformApplication.Current?.Services?.GetService<InventoryService>()
            ?? Application.Current?.Handler?.MauiContext?.Services?.GetService<InventoryService>()
            ?? new InventoryService(null!);
    }

    private async Task NavigateToAsync(string route)
    {
        try
        {
            await Shell.Current.GoToAsync(route);
        }
        catch
        {
            await Shell.Current.GoToAsync($"//{route}");
        }
    }

    private async void OnGoodsInClicked(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new StockWorkspacePage());
    }

    private async void OnGoodsOutClicked(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new StockWorkspacePage());
    }

    private async void OnInventoryClicked(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new StockWorkspacePage());
    }

    private async void OnDashboardNavClicked(object? sender, EventArgs e)
    {
        await NavigateToAsync(nameof(MainPage));
    }

    private async void OnOpenTravelDirectionsClicked(object? sender, EventArgs e)
    {
        var start = TravelStart.Text?.Trim();
        var destination = TravelDestination.Text?.Trim();
        if (string.IsNullOrEmpty(start) || string.IsNullOrEmpty(destination))
        {
            await DisplayAlertAsync("Work travel plan", "Enter both Point A and Point B.", "OK");
            return;
        }

        var directionsUrl = "https://www.google.com/maps/dir/?api=1&travelmode=driving" +
            $"&origin={Uri.EscapeDataString(start)}&destination={Uri.EscapeDataString(destination)}";
        if (directionsUrl.Length > 2048)
        {
            await DisplayAlertAsync("Work travel plan", "Shorten the addresses and try again.", "OK");
            return;
        }

        Preferences.Default.Set(TravelStartKey, start);
        Preferences.Default.Set(TravelDestinationKey, destination);
        try
        {
            if (await Launcher.Default.OpenAsync(new Uri(directionsUrl)))
                return;
        }
        catch (Exception ex) when (ex is InvalidOperationException or NotSupportedException)
        {
            System.Diagnostics.Debug.WriteLine(ex);
        }

        await DisplayAlertAsync("Work travel plan", "Couldn't open Google Maps on this device.", "OK");
    }

    private async void OnStatusCardTapped(object? sender, TappedEventArgs e)
    {
        await Navigation.PushAsync(new StockWorkspacePage());
    }
}
