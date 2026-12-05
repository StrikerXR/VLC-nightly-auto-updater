using VlcNightlyUpdater.Services;
using VlcNightlyUpdater.Views;

namespace VlcNightlyUpdater;

/// <summary>
/// The activity log: every status line that settles (up to date, installed, a problem) is saved by Services/ActivityLog.cs
/// and listed in the Builds tab. "Clear activity" empties it. Wiring is in MainWindow.xaml.cs; the list is in Views/BuildsPanel.xaml.cs.
/// </summary>
public sealed partial class MainWindow
{
    private void OnStatusSettled(object? sender, StatusSettled s) =>
        Builds.SetActivity(ActivityLog.Add(s.Title, s.Detail));

    private void OnActivityClearRequested(object? sender, EventArgs e) =>
        Builds.SetActivity(ActivityLog.Clear());
}
