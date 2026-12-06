namespace VlcNightlyUpdater.Services;

/// <summary>
/// Names the Windows version for "Copy diagnostics", so a report says "Windows 11 26H2" instead of a bare build number.
/// Builds listed in <see cref="Known"/> get their marketing name; any other build is named by Windows family only, so a
/// newer release still reads correctly before this list is updated. Add a row for each new feature update (the build
/// numbers are in Microsoft's Windows 11 version history).
/// </summary>
public static class WindowsInfo
{
    private static readonly (int Build, string Name)[] Known =
    [
        (19045, "Windows 10 22H2"),
        (22000, "Windows 11 21H2"),
        (22621, "Windows 11 22H2"),
        (22631, "Windows 11 23H2"),
        (26100, "Windows 11 24H2"),
        (26200, "Windows 11 25H2"),
        (28000, "Windows 11 26H1"),
        (26300, "Windows 11 26H2"),
    ];

    /// <summary>For example "Windows 11 26H2 (build 26300)".</summary>
    public static string Describe()
    {
        var build = Environment.OSVersion.Version.Build;
        return $"{Name(build)} (build {build})";
    }

    /// <summary>The marketing name for a build number, or the Windows family when the build isn't listed.</summary>
    public static string Name(int build)
    {
        foreach (var (known, name) in Known)
            if (known == build) return name;
        return build < 22000 ? "Windows 10" : "Windows 11";
    }
}
