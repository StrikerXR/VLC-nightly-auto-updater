using Microsoft.UI.Xaml.Controls;
using VlcNightlyUpdater.Services;

namespace VlcNightlyUpdater.Views;

public sealed partial class BuildTiles : UserControl
{
    public BuildTiles() => InitializeComponent();

    public void SetInstalled(string? folder, VlcArch? arch)
    {
        Installed.Value = folder ?? "\u2014";
        Installed.Sub = Format.Join(Format.Pretty(folder), NoBreak(arch?.Label()));
    }

    public void SetLatest(BuildInfo? latest)
    {
        if (latest is null) return;
        Latest.Value = latest.Folder;
        Latest.Sub = Format.Join(Format.Pretty(latest.Folder), NoBreak(latest.Arch.Label()));
    }

    /// <summary>value: "47", "0" or "\u2014"; caption: the muted line under it.</summary>
    public void SetBehind(string value, string caption)
    {
        Behind.Value = value;
        Behind.Sub = caption;
    }

    /// <summary>A non-breaking hyphen on screen only, so "64-bit" never wraps to "64-" / "bit" in a narrow tile.</summary>
    private static string? NoBreak(string? label) => label?.Replace("-", "\u2011");
}
