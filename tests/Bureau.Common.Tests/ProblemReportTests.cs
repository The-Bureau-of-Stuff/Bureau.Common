using Bureau.Common.About;

namespace Bureau.Common.Tests;

public class ProblemReportTests
{
    [Fact]
    public void MailUri_EscapesBodySoAmpersandsAndLineBreaksSurvive()
    {
        string body = "Saved A & B\r\n---\r\nClickTo: PDF 1.0.2";

        Uri uri = ProblemReport.MailUri("ClickTo: PDF 1.0.2 — problem report", body);

        string query = uri.OriginalString[(uri.OriginalString.IndexOf('?') + 1)..];
        Dictionary<string, string> fields = query.Split('&')
            .Select(pair => pair.Split('=', 2))
            .ToDictionary(pair => pair[0], pair => Uri.UnescapeDataString(pair[1]));

        Assert.Equal(["subject", "body"], fields.Keys);
        Assert.Equal(body, fields["body"]);
        Assert.StartsWith($"mailto:{ProblemReport.SupportEmail}?", uri.OriginalString);
    }

    [Fact]
    public void DiagnosticInfo_NamesTheAppVersionWindowsAndSdk()
    {
        string info = ProblemReport.DiagnosticInfo("ClickTo: PDF", "1.0.2", new Version(10, 0, 26300, 0));

        Assert.Equal(
            ["ClickTo: PDF 1.0.2", "Windows 10.0.26300.0", $"WindowsAppSDK {ProblemReport.WindowsAppSdkVersion}"],
            info.Split(Environment.NewLine));
    }
}
