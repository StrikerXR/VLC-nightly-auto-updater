using VlcNightlyUpdater.Services;

/// <summary>
/// Puts the green "Verified" check on the build tile whose build is the one in the verified-build file
/// (Services/VerifiedBuild.cs). Started by the check flow; fire and forget, so it never slows or blocks a check.
/// </summary>
namespace VlcNightlyUpdater;

public sealed partial class MainWindow
{
    private async Task ShowVerifiedAsync()
    {
        var build = await VerifiedBuild.FetchAsync(Ct);
        if (!Ct.IsCancellationRequested) Tiles.SetVerified(build);
    }
}
