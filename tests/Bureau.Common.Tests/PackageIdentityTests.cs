namespace Bureau.Common.Tests;

public class PackageIdentityTests
{
    // The test host has no package identity, exactly like the `dotnet run` dev loop. If
    // Package.Current ever throws something other than the exception PackageIdentity catches,
    // this fails instead of the About dialog crashing on open.
    [Fact]
    public void FamilyName_WhenUnpackaged_IsNull()
    {
        Assert.Null(PackageIdentity.FamilyName);
    }

    // Same exception path as above. RatingPrompt relies on this being false, not throwing, so the
    // dev loop never reaches the Store API.
    [Fact]
    public void IsFromStore_WhenUnpackaged_IsFalse()
    {
        Assert.False(PackageIdentity.IsFromStore);
    }
}
