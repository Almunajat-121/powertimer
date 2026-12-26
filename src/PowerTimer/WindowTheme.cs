using System.Windows;
using System.Windows.Media;
using Microsoft.Win32;

namespace PowerTimer;

internal enum ThemeChoice { System, Light, Dark }

internal static class WindowTheme
{
    private static readonly Dictionary<string, (Brush Dark, Brush Light)> Colors = new()
    {
        ["CanvasBrush"] = Pair("#1B1D1F", "#F6F8F9"),
        ["Panel"] = Pair("#232529", "#FFFFFF"),
        ["ControlBorder"] = Pair("#464B54", "#BCC8CC"),
        ["Ink"] = Pair("#E2E3E7", "#19272D"),
        ["Muted"] = Pair("#B8BCC5", "#50616A"),
        ["Accent"] = Pair("#6DE4BC", "#006B58"),
        ["OnAccent"] = Pair("#111416", "#FFFFFF"),
        ["Warning"] = Pair("#FFC226", "#935000"),
        ["Error"] = Pair("#FFAAAA", "#AC2525"),
        ["Focus"] = Pair("#9DCBFF", "#165CC4"),
        ["Selection"] = Pair("#192D27", "#DDF5EE")
    };

    private static (Brush, Brush) Pair(string dark, string light)
    {
        static Brush Create(string hex)
        {
            var brush = new SolidColorBrush((Color)ColorConverter.ConvertFromString(hex));
            brush.Freeze();
            return brush;
        }
        return (Create(dark), Create(light));
    }

    private static bool UsesLightApps()
    {
        try
        {
            return Registry.GetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize",
                "AppsUseLightTheme", 1) is not 0;
        }
        catch (Exception error) when (error is UnauthorizedAccessException or System.Security.SecurityException or System.IO.IOException)
        {
            return false;
        }
    }

    public static void Apply(Window window, ThemeChoice theme, bool highContrast)
    {
        bool light = theme == ThemeChoice.System ? UsesLightApps() : theme == ThemeChoice.Light;
        foreach (var (key, pair) in Colors)
        {
            window.Resources[key] = highContrast ? key switch
            {
                "CanvasBrush" or "Panel" or "Selection" or "OnAccent" => SystemColors.WindowBrush,
                _ => SystemColors.WindowTextBrush
            } : light ? pair.Light : pair.Dark;
        }
    }
}
