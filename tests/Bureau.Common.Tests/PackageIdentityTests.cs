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
}
