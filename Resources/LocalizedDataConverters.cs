using System.Globalization;
using Microsoft.Maui.Controls;
using SiteSyncTracker.Resources.Strings;

namespace SiteSyncTracker.Resources;

public sealed class InventoryStatusConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture) => (value as string) switch
    {
        "In Transit" => TranslateExtension.Get("InTransit"),
        "Delivered to Yard" => TranslateExtension.Get("DeliveredToYard"),
        "Staged on Level" => TranslateExtension.Get("StagedOnLevel"),
        "Installed" => TranslateExtension.Get("Installed"),
        _ => value ?? string.Empty
    };

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}

public sealed class InventoryLocationConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture) => (value as string) switch
    {
        "Main Laydown Yard" => TranslateExtension.Get("MainLaydownYard"),
        "Level 1 Structure" => TranslateExtension.Get("LevelOneStructure"),
        _ => value ?? string.Empty
    };

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}