using System.Runtime.InteropServices;
using Microsoft.UI.Xaml;
using Windows.Services.Store;
using Windows.Storage;
using WinRT.Interop;

namespace Bureau.Common;

public static class RatingPrompt
{
    private const string ShownSettingKey = "Bureau.RatingPrompt.Shown";

    /// <summary>
    /// Shows the Store's own rate-and-review dialog, at most once per install. Call it only after
    /// a clean save — no error, no skipped files, no missing codec — so the prompt never reaches
    /// someone the app just let down (growth-plan.md §1.1). Does nothing unless the app came from
    /// the Store.
    /// </summary>
    public static async Task RequestOnceAsync(Window window)
    {
        // RequestRateAndReviewAppAsync crashes a sideloaded, developer-signed package outright: an
        // access violation inside Windows.ApplicationModel.Store.dll that no catch can stop
        // (ClickTo: Images 0.7, before its first Store release, on every first clean save).
        // Unpackaged, the API has no package identity at all. Neither can be rated anyway.
        if (!PackageIdentity.IsFromStore)
        {
            return;
        }

        if (!TryClaim(ApplicationData.Current.LocalSettings.Values))
        {
            return;
        }

        StoreContext context = StoreContext.GetDefault();
        InitializeWithWindow.Initialize(context, WindowNative.GetWindowHandle(window));
        try
        {
            await context.RequestRateAndReviewAppAsync();
        }
        catch (COMException)
        {
            // The save the user asked for already succeeded; a failed prompt must not turn that
            // into an error message.
        }
    }

    /// <summary>
    /// Records the one prompt this install gets. Returns false if it has already been used.
    /// </summary>
    // Claimed before the request rather than on its result, so a decline, a Store error and a
    // crash mid-dialog all count as the one prompt.
    internal static bool TryClaim(IDictionary<string, object> settings)
    {
        if (settings.ContainsKey(ShownSettingKey))
        {
            return false;
        }

        settings[ShownSettingKey] = true;
        return true;
    }
}
