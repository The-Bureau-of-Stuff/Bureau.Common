using Windows.ApplicationModel;

namespace Bureau.Common;

internal static class PackageIdentity
{
    /// <summary>
    /// The running app's package family name, or null when it has no package identity — the
    /// unpackaged `dotnet run` dev loop, where Package.Current throws rather than returning null.
    /// </summary>
    public static string? FamilyName
    {
        get
        {
            try
            {
                return Package.Current.Id.FamilyName;
            }
            catch (InvalidOperationException)
            {
                return null;
            }
        }
    }
}
