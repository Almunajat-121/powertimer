using System.IO;

namespace PowerTimer.Services;

internal static class ThemePreference
{
    public static async Task<ThemeChoice> LoadAsync(string path)
    {
        try
        {
            if (File.Exists(path) && Enum.TryParse<ThemeChoice>(await File.ReadAllTextAsync(path), out var theme)
                && Enum.IsDefined(theme)) return theme;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { }
        return ThemeChoice.System;
    }

    public static async Task SaveAsync(string path, ThemeChoice theme)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            await File.WriteAllTextAsync(path, theme.ToString());
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            // Preferensi tampilan tidak boleh menghalangi pengguna keluar.
        }
    }
}
