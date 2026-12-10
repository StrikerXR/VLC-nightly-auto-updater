/// <summary>
/// Red/green changed characters on the build tiles: before an update (installed vs. the waiting nightly) and once
/// after it (until the next check). Off with AppState.HighlightChanges.
/// </summary>
namespace VlcNightlyUpdater;

public sealed partial class MainWindow
{
    private (string From, string To)? _justUpdated;

    private void RefreshHighlight()
    {
        Tiles.ClearHighlight();
        if (!_state.HighlightChanges) return;

        if (_justUpdated is { } done && _state.InstalledBuild == done.To)
            Tiles.ShowUpdated(done.From, done.To);
        else if (_state.InstalledBuild is { } have && _latest is { } latest &&
                 string.CompareOrdinal(have, latest.Folder) < 0)
            Tiles.ShowPending(have, latest.Folder);
    }
}
