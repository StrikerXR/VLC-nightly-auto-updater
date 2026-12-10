using Microsoft.UI.Xaml.Controls;

/// <summary>Windows allows ONE ContentDialog at a time and throws on a second. Every dialog goes through here and waits its turn.</summary>
namespace VlcNightlyUpdater;

public sealed partial class MainWindow
{
    private readonly SemaphoreSlim _dialogGate = new(1, 1);

    private async Task<ContentDialogResult> ShowDialogAsync(ContentDialog dialog)
    {
        await _dialogGate.WaitAsync(_cts.Token);
        try { return await dialog.ShowAsync(); }
        finally { _dialogGate.Release(); }
    }
}
