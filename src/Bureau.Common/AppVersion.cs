using System.Reflection;

namespace Bureau.Common;

public static class AppVersion
{
    /// <summary>
    /// The app's three-part version ("1.0.2"), from Directory.Build.props via the app's assembly.
    /// </summary>
    // The entry assembly, not GetExecutingAssembly(): from inside this library that would report
    // Bureau.Common's own version instead of the app's.
    public static string Current { get; } =
        Assembly.GetEntryAssembly()?.GetName().Version?.ToString(3) ?? "?";
}
