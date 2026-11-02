using Bureau.Common.About;

namespace Bureau.Common.Tests;

public class BureauAppsTests
{
    private const string PdfFamilyName = "TheBureauofStuff.ClickToPDF_xr5q6h7gmh0sm";
    private const string SlideshowFamilyName = "TheBureauofStuff.ClickToSlideshow_xr5q6h7gmh0sm";
    private const string ImagesFamilyName = "TheBureauofStuff.ClickToImages_xr5q6h7gmh0sm";
    private const string SpeechFamilyName = "TheBureauofStuff.ClickToSpeech_xr5q6h7gmh0sm";

    [Fact]
    public void Others_ExcludesTheRunningApp()
    {
        IReadOnlyList<BureauApp> others = BureauApps.Others(PdfFamilyName);

        Assert.DoesNotContain(others, app => app.PackageFamilyName == PdfFamilyName);
        Assert.Contains(others, app => app.PackageFamilyName == SlideshowFamilyName);
    }

    [Fact]
    public void Others_WhenUnpackaged_ReturnsTheFullListInOrder()
    {
        IReadOnlyList<BureauApp> others = BureauApps.Others(runningFamilyName: null);

        Assert.Equal(
            [PdfFamilyName, SlideshowFamilyName, ImagesFamilyName, SpeechFamilyName],
            others.Select(app => app.PackageFamilyName));
    }

    [Fact]
    public void StoreUri_IsTheStoreAppDeepLink_NotAWebUrl()
    {
        BureauApp pdf = BureauApps.Others(runningFamilyName: null).Single(app => app.PackageFamilyName == PdfFamilyName);

        Assert.Equal("ms-windows-store://pdp/?ProductId=9NF364X93V6L", pdf.StoreUri.OriginalString);
    }
}
