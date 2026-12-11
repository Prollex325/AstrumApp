using AstrumApp.Models;
using Microsoft.IdentityModel.Tokens;
using System;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Security.Policy;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;


namespace AstrumApp.Services
{
    public class LocalMusicTrack
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public string? License { get; set; }
        public string? LicenseUrl { get; set; }
        public string? SourceUrl { get; set; }
        public int SortOrder { get; set; }
        public DateTime UpdatedAt { get; set; }

        [JsonIgnore]
        public string LocalPath => Path.Combine(AppPaths.MusicFolder, Path.GetFileName(FilePath));
    }

    public class MusicLibraryService
    {
        public List<LocalMusicTrack> TracksList = new();
        public event Action? LibraryChanged;


        public async Task InitializeAsync()
        {
            TracksList = await LoadManifestAsync();
            App.MusicService.SetPlaylist(new(TracksList));
        }

        public async Task GetTracks()
        {
            var Music = App.MusicService;
            var tracks = await App.Supabase.GetTracksAsync();
            List<LocalMusicTrack> listToDelete = new();

            Directory.CreateDirectory(AppPaths.MusicFolder);

            foreach (var track in tracks)
            {
                string downloadPath = $"https://nkcwhcqwdsizpravcjfu.supabase.co/storage/v1/object/public/music/{track.FilePath}";

                string localPath = Path.Combine(AppPaths.MusicFolder, Path.GetFileName(track.FilePath));

                if (File.Exists(localPath)) continue;

                await DownloadFileAsync(downloadPath, localPath);

                Debug.WriteLine($"Downloaded: {localPath}");
            }

            foreach (var localTrack in TracksList)
            {
                if (listToDelete.Any(x => x.Id == Music.CurrentTrack?.Id))
                {
                    listToDelete.Add(localTrack);
                }
            }

            if (listToDelete.Contains(Music.CurrentTrack))
            {
                Music.CloseMusic();
            }

            foreach (var fileToDelte in listToDelete)
            {
                File.Delete(fileToDelte.LocalPath);
            }

            var localTracks = tracks.Select(track => new LocalMusicTrack
            {
                Id = track.Id,
                Title = track.Title,
                Author = track.Author,
                FilePath = track.FilePath,
                License = track.License,
                LicenseUrl = track.LicenseUrl,
                SourceUrl = track.SourceUrl,
                SortOrder = track.SortOrder,
                UpdatedAt = track.UpdatedAt
            }).ToList();

            bool changed = !TracksList.Select(x => x.Id)
                .SequenceEqual(localTracks.Select(x => x.Id));


            await SaveManifestAsync(localTracks);

            TracksList = localTracks;

            if (changed)
                App.MusicService.SetPlaylist(new(TracksList));
        }

        public async Task DownloadFileAsync(string url, string filePath)
        {
            using var client = new HttpClient();

            using var stream = await client.GetStreamAsync(url);
            using var file = File.Create(filePath);

            await stream.CopyToAsync(file);
        }

        private async Task SaveManifestAsync(List<LocalMusicTrack> localTracks)
        {
            string path = Path.Combine(AppPaths.MusicFolder, "manifest.json");
            
            string json = JsonSerializer.Serialize(localTracks, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            await File.WriteAllTextAsync(path, json);
        }

        private async Task<List<LocalMusicTrack>> LoadManifestAsync()
        {
            string path = Path.Combine(AppPaths.MusicFolder, "manifest.json");

            if (!File.Exists(path))
                return new List<LocalMusicTrack>();

            string json = await File.ReadAllTextAsync(path);

            var tracks = JsonSerializer.Deserialize<List<LocalMusicTrack>>(json);
            return tracks ?? new();
        }
    }
}
