using System.Runtime.InteropServices;
using Microsoft.UI.Xaml;
using WinRT.Interop;

namespace Bureau.Common;

public static class TitleBarTheme
{
    private const int DwmwaUseImmersiveDarkMode = 20;

    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int value, int valueSize);

    /// <summary>
    /// Keeps the window's native title bar in step with <paramref name="root"/>'s light/dark
    /// theme, now and whenever Windows' theme changes while the app is running.
    /// </summary>
    // The native title bar isn't part of the XAML visual tree, so it doesn't pick up the client
    // area's theme: DWM draws it separately and defaults to light whatever ThemeResource resolves
    // to. ActualTheme already reflects the system app-mode setting, so mirror it into DWM.
    public static void Follow(Window window, FrameworkElement root)
    {
        IntPtr hwnd = WindowNative.GetWindowHandle(window);
        Apply(hwnd, root.ActualTheme);
        root.ActualThemeChanged += (sender, _) => Apply(hwnd, sender.ActualTheme);
    }

    private static void Apply(IntPtr hwnd, ElementTheme theme)
    {
        int value = theme == ElementTheme.Dark ? 1 : 0;
        DwmSetWindowAttribute(hwnd, DwmwaUseImmersiveDarkMode, ref value, sizeof(int));
    }
}
