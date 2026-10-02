using Microsoft.Windows.ApplicationModel.Resources;

namespace Bureau.Common;

internal static class Strings
{
    // This library's .resw is merged into the app's PRI under its own "Bureau.Common/Resources"
    // map. A parameterless ResourceLoader would read the app's map instead and miss every key.
    // (x:Uid in this library's own XAML needs no prefix — XAML picks the map from the file's URI.)
    private static readonly ResourceLoader Loader =
        new(ResourceLoader.GetDefaultResourceFilePath(), "Bureau.Common/Resources");

    public static string Get(string key) => Loader.GetString(key);
}
