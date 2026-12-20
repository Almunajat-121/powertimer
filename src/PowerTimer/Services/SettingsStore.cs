using System.IO;
using System.Text.Json;
using PowerTimer.Core;

namespace PowerTimer.Services;

public sealed record SettingsResult(PowerAction Action, int DurationMinutes, string? Warning = null);

public sealed class SettingsStore(string path)
{
    private readonly SemaphoreSlim writes = new(1, 1);

    public Task<SettingsResult> LoadAsync() => Task.Run(() =>
    {
        try
        {
            return Read().Settings;
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            return Defaults("Preferensi tidak dapat dibaca. Pilihan awal digunakan.");
        }
    });

    public async Task<bool> SaveAsync(PowerAction action, int durationMinutes)
    {
        if (!Enum.IsDefined(action) || durationMinutes is < 1 or > 1440)
            return false;

        await writes.WaitAsync().ConfigureAwait(false);
        try
        {
            return await Task.Run(() => Save(action, durationMinutes)).ConfigureAwait(false);
        }
        finally
        {
            writes.Release();
        }
    }

    private bool Save(PowerAction action, int durationMinutes)
    {
        string? temp = null;
        try
        {
            var folder = Path.GetDirectoryName(Path.GetFullPath(path))!;
            Directory.CreateDirectory(folder);
            var candidate = Path.Combine(folder, Path.GetRandomFileName());
            using (var stream = new FileStream(candidate, FileMode.CreateNew, FileAccess.Write))
            {
                temp = candidate;
                JsonSerializer.Serialize(stream, new { schemaVersion = 1, lastAction = action.ToString(), durationMinutes });
            }

            if (!Read().CanWrite)
                return false;

            File.Move(temp, path, overwrite: true);
            temp = null;
            return true;
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            return false;
        }
        finally
        {
            if (temp != null)
            {
                try { File.Delete(temp); }
                catch (Exception error) when (error is IOException or UnauthorizedAccessException)
                {
                    // Penyimpanan sudah gagal. Pembersihan berkas sementara juga tidak diizinkan.
                }
            }
        }
    }

    private (SettingsResult Settings, bool CanWrite) Read()
    {
        try
        {
            using var json = JsonDocument.Parse(File.ReadAllBytes(path));
            var root = json.RootElement;
            if (root.ValueKind == JsonValueKind.Object && root.TryGetProperty("schemaVersion", out var version))
            {
                if (version.ValueKind != JsonValueKind.Number || !version.TryGetInt32(out var schema) || schema != 1)
                    return (Defaults("Versi preferensi tidak didukung. Berkas asli dipertahankan."), false);

                if (root.TryGetProperty("lastAction", out var name) && name.ValueKind == JsonValueKind.String
                    && Enum.TryParse<PowerAction>(name.GetString(), out var action)
                    && Enum.IsDefined(action) && action.ToString() == name.GetString()
                    && root.TryGetProperty("durationMinutes", out var duration) && duration.ValueKind == JsonValueKind.Number
                    && duration.TryGetInt32(out var minutes) && minutes is >= 1 and <= 1440)
                    return (new SettingsResult(action, minutes), true);
            }
        }
        catch (Exception error) when (error is FileNotFoundException or DirectoryNotFoundException)
        {
            return (Defaults(), true);
        }
        catch (JsonException)
        {
            // Gunakan penanganan yang sama untuk sintaks dan nilai yang rusak.
        }

        return (Defaults("Preferensi rusak. Pilihan awal digunakan."), true);
    }

    private static SettingsResult Defaults(string? warning = null) => new(PowerAction.Shutdown, 30, warning);
}
