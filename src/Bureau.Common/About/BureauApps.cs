namespace Bureau.Common.About;

/// <summary>
/// One app in the "More from The Bureau of Stuff" panel. NameKey and BlurbKey are keys in this
/// library's Resources.resw; IconFileName is under Assets/AppIcons.
/// </summary>
public sealed record BureauApp(
    string PackageFamilyName, string StoreId, string NameKey, string BlurbKey, string IconFileName)
{
    // The Store app's own deep link rather than apps.microsoft.com, so the user lands where they
    // are already signed in and one click from installing.
    public Uri StoreUri => new($"ms-windows-store://pdp/?ProductId={StoreId}");
}

public static class BureauApps
{
    // Hardcoded on purpose: every app promises it makes no network connections, so the list can
    // never be fetched (docs/cross-promo-panel-brief.md §2). Adding an app means editing this
    // list, then bumping the submodule in each app at its next release. List only apps that will
    // be live in the Store before any build carrying this list reaches it — someone should be
    // able to install everything the panel names. An app not yet live can be listed when the
    // release order guarantees that. Identities come from Partner Center →
    // Product identity (docs/family-guide.md §0); don't construct them by hand.
    private static readonly BureauApp[] All =
    [
        new("TheBureauofStuff.ClickToPDF_xr5q6h7gmh0sm", "9NF364X93V6L",
            "AppPdfName", "AppPdfBlurb", "ClickToPDF.png"),
        new("TheBureauofStuff.ClickToSlideshow_xr5q6h7gmh0sm", "9PLKC14MGC3N",
            "AppSlideshowName", "AppSlideshowBlurb", "ClickToSlideshow.png"),
        new("TheBureauofStuff.ClickToImages_xr5q6h7gmh0sm", "9NW19CXQRLL7",
            "AppImagesName", "AppImagesBlurb", "ClickToImages.png"),
        new("TheBureauofStuff.ClickToSpeech_xr5q6h7gmh0sm", "9N37B96CS0P5",
            "AppSpeechName", "AppSpeechBlurb", "ClickToSpeech.png"),
    ];

    /// <summary>Every listed app except the one that is running.</summary>
    public static IReadOnlyList<BureauApp> Others() => Others(PackageIdentity.FamilyName);

    // Unpackaged (null family name) returns the full list rather than guessing which app this is.
    internal static IReadOnlyList<BureauApp> Others(string? runningFamilyName) =>
        All.Where(app => app.PackageFamilyName != runningFamilyName).ToArray();
}
