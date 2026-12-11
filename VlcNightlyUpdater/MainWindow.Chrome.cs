using System.Runtime.InteropServices;
using Microsoft.UI;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media.Imaging;
using Windows.Graphics;

namespace VlcNightlyUpdater;

/// <summary>Window look and size: title bar, OLED black background, icon and logo, start size. Sizes live in AppConfig.</summary>
public sealed partial class MainWindow
{
    [DllImport("user32.dll")]
    private static extern uint GetDpiForWindow(IntPtr hwnd);

    private static bool IsDecember => DateTime.Now.Month == 12;

    private void SetupWindow()
    {
        // No classic title bar: our own header is the drag region, only the native min/close buttons remain.
        ExtendsContentIntoTitleBar = true;
        SetTitleBar(TitleBarArea);

        if (AppWindowTitleBar.IsCustomizationSupported())
        {
            var tb = AppWindow.TitleBar;
            tb.ButtonBackgroundColor = Colors.Transparent;
            tb.ButtonInactiveBackgroundColor = Colors.Transparent;
            // Dark app on a black window: say so explicitly, whatever light or dark mode Windows itself is in.
            tb.ButtonForegroundColor = TokenColor("VnuCaptionForegroundColor");
            tb.ButtonHoverForegroundColor = TokenColor("VnuCaptionForegroundColor");
            tb.ButtonPressedForegroundColor = TokenColor("VnuCaptionForegroundColor");
            tb.ButtonInactiveForegroundColor = TokenColor("VnuCaptionInactiveForegroundColor");
            tb.ButtonHoverBackgroundColor = TokenColor("VnuCaptionHoverColor");
            tb.ButtonPressedBackgroundColor = TokenColor("VnuCaptionPressedColor");
        }

        if (AppWindow.Presenter is OverlappedPresenter p) p.IsMaximizable = false; // resizable, but no maximize

        // December: the window and taskbar icon wears a Santa hat. Any other month: the normal icon.
        var assets = Path.Combine(AppContext.BaseDirectory, "Assets");
        var icon = Path.Combine(assets, IsDecember ? "app-christmas.ico" : "app.ico");
        if (!File.Exists(icon)) icon = Path.Combine(assets, "app.ico");
        try { AppWindow.SetIcon(icon); } catch { }

        // The same artwork, as a PNG, in our own title bar.
        try
        {
            var logo = Path.Combine(assets, "app-logo.png");
            if (File.Exists(logo)) LogoImage.Source = new BitmapImage(new Uri(logo));
        }
        catch { }

        // Size in DIPs -> pixels (never bigger than the screen), then center on the current display.
        var hwnd = WinRT.Interop.WindowNative.GetWindowHandle(this);
        var scale = GetDpiForWindow(hwnd) / 96.0;
        var area = DisplayArea.GetFromWindowId(AppWindow.Id, DisplayAreaFallback.Nearest).WorkArea;
        int w = Math.Min((int)(AppConfig.WindowWidth * scale), area.Width - 40);
        int h = Math.Min((int)(AppConfig.WindowHeight * scale), area.Height - 40);
        AppWindow.Resize(new SizeInt32(w, h));
        AppWindow.Move(new PointInt32(area.X + (area.Width - w) / 2, area.Y + (area.Height - h) / 2));
    }

    private static Windows.UI.Color TokenColor(string key) => (Windows.UI.Color)Application.Current.Resources[key];
}
