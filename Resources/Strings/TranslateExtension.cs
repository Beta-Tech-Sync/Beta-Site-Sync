using System.Globalization;
using System.Resources;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Xaml;

namespace SiteSyncTracker.Resources.Strings;

[ContentProperty(nameof(Key))]
public sealed class TranslateExtension : IMarkupExtension
{
    private static readonly ResourceManager ResourceManager = new(
        "SiteSyncTracker.Resources.Strings.AppResources",
        typeof(TranslateExtension).Assembly);

    public string Key { get; set; } = string.Empty;

    public object ProvideValue(IServiceProvider serviceProvider) =>
        Get(Key);

    public static string Get(string key) =>
        ResourceManager.GetString(key, CultureInfo.CurrentUICulture) ?? key;
}