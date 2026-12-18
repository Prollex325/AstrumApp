using System;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Threading;

namespace AstrumApp.SettingsManager;

public class AppSettingsService
{
    public Action? SettingsSaved;

    public bool SnowEnabled => Settings.SnowEnabled;
    public bool GarlandEnabled => Settings.GarlandEnabled;
    public bool MusicEnabled => Settings.MusicEnabled;
    public double MusicVolume => Settings.MusicVolume;
    public int CompletedLevels => Settings.CompletedLevels;
    public int StarfallBestScore => Settings.StartfallBestScore;
    private readonly string _filePath;
    private readonly SemaphoreSlim _saveSemaphore = new(1, 1);
    private readonly DispatcherTimer _volumeSaveTimer = new()
    {
        Interval = TimeSpan.FromMilliseconds(500)
    };

    private readonly JsonSerializerOptions _jsonOptions = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public AppSettings Settings { get; private set; } = new();

    public AppSettingsService()
    {
        string directory = AppPaths.AppFolder;

        _filePath = Path.Combine(directory, "settings.json");

        _volumeSaveTimer.Tick += async (s, e) =>
        {
            _volumeSaveTimer.Stop();
            await SaveAsync();
        };
    }

    public async Task SetSnowEnabled(bool enabled)
    {
        Settings.SnowEnabled = enabled;
        await SaveAsync();
    }

    public async Task SetGarlandEnabled(bool enabled)
    {
        Settings.GarlandEnabled = enabled;
        await SaveAsync();
    }

    public async Task SetMusicEnabled(bool enabled)
    {
        Settings.MusicEnabled = enabled;
        await SaveAsync();
    }

    public void SetMusicVolume(double volume)
    {
        volume = Math.Clamp(volume, 0.0, 1.0);

        if (Settings.MusicVolume == volume) return;

        Settings.MusicVolume = volume;

        _volumeSaveTimer.Stop();
        _volumeSaveTimer.Start();
    }

    public async Task SetCompletedLevels(int level)
    {
        Settings.CompletedLevels = level;
        await SaveAsync();
    }

    public async Task SetStarfallBestScore(int score)
    {
        Settings.StartfallBestScore = score;
        await SaveAsync();
    }

    public async Task LoadAsync()
    {
        if (!File.Exists(_filePath))
        {
            Settings = new AppSettings();
            return;
        }

        try
        {
            string json = await File.ReadAllTextAsync(_filePath);

            Settings = JsonSerializer.Deserialize<AppSettings>(
                json, _jsonOptions
            ) ?? new AppSettings();

            await SaveAsync();
        }
        catch (JsonException)
        {
            Settings = new AppSettings();
        }
    }

    public async Task SaveAsync()
    {
        await _saveSemaphore.WaitAsync();

        try
        {
            string directory = Path.GetDirectoryName(_filePath)!;
            Directory.CreateDirectory(directory);

            string json = JsonSerializer.Serialize(Settings, _jsonOptions);

            string tempPath = _filePath + ".tmp";

            await File.WriteAllTextAsync(tempPath, json);

            File.Move(tempPath, _filePath, true);
        }
        finally
        {
            _saveSemaphore.Release();
        }

        SettingsSaved?.Invoke();
    }
    public async Task FlushAsync()
    {
        _volumeSaveTimer.Stop();

        await SaveAsync();
    }
}