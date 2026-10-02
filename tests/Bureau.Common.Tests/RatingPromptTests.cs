namespace Bureau.Common.Tests;

public class RatingPromptTests
{
    [Fact]
    public void TryClaim_SucceedsOnlyOncePerSettingsStore()
    {
        var settings = new Dictionary<string, object>();

        Assert.True(RatingPrompt.TryClaim(settings));
        Assert.False(RatingPrompt.TryClaim(settings));
    }

    [Fact]
    public void TryClaim_PersistsTheClaimInTheSettingsStore()
    {
        // A fresh dictionary holding what the first claim wrote stands in for the next launch.
        var firstLaunch = new Dictionary<string, object>();
        RatingPrompt.TryClaim(firstLaunch);

        var nextLaunch = new Dictionary<string, object>(firstLaunch);

        Assert.False(RatingPrompt.TryClaim(nextLaunch));
    }
}
