namespace Bureau.Common.About;

internal static class ProblemReport
{
    // Dedicated Bureau of Stuff support account, deliberately not the developer's personal
    // address — shared by every app and every future release.
    public const string SupportEmail = "thebureauofstuff@gmail.com";

    // Microsoft.UI.Xaml.dll's own assembly version does NOT track the WindowsAppSDK package
    // version: it has reported 3.0.0 across many releases. Reporting that would mislead a
    // version-specific bug report, so this is a manual constant — bump it with the
    // PackageReference in Bureau.Common.csproj and in every app.
    public const string WindowsAppSdkVersion = "2.3.1";

    public static string DiagnosticInfo(string productName, string appVersion, Version windowsVersion) =>
        string.Join(Environment.NewLine,
            $"{productName} {appVersion}",
            $"Windows {windowsVersion}",
            $"WindowsAppSDK {WindowsAppSdkVersion}");

    // mailto: can carry a subject and body but never an attachment, so the body carries the
    // diagnostic info itself and asks for the log rather than promising it was sent.
    public static Uri MailUri(string subject, string body) =>
        new($"mailto:{SupportEmail}?subject={Uri.EscapeDataString(subject)}&body={Uri.EscapeDataString(body)}");
}
