using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows.Media;

namespace AstrumApp.Services
{
    public class MusicService
    {
        public bool HasTracks => Playlist.Length > 0;
        public bool IsPlaying { get; private set; }
        public bool CanNextTrack => _currentTrackIndex + 1 < Playlist.Length;
        public bool CanPreviousTrack => HasTracks && _currentTrackIndex > 0;
        public double Volume => Music.Volume;

        public string CurrentTrack => HasTracks
            ? Uri.UnescapeDataString(Path.GetFileNameWithoutExtension(Playlist[_currentTrackIndex]))
            : string.Empty;
        public IReadOnlyList<string> Tracks => Array.AsReadOnly(Playlist);
        public int CurrentTrackIndex => _currentTrackIndex;

        public event Action? PlaybackChanged;

        private MediaPlayer Music { get; set; } = new();
        private string[] Playlist { get; set; } = [];
        private int _currentTrackIndex = 0;

        public void StartMusic()
        {
            Playlist = LoadFromFile();
            if (Playlist.Length == 0)
            {
                return;
            }

            Random.Shared.Shuffle(Playlist);

            Music.Volume = 0.2;
            Music.MediaEnded += Music_MediaEnded;

            PlayCurrentTrack();

            IsPlaying = true;
        }
        public void NextTrack()
        {
            if (CanNextTrack)
            {
                _currentTrackIndex++;
                PlayCurrentTrack();
            }
        }

        public void PreviousTrack()
        {
            if (CanPreviousTrack)
            {
                _currentTrackIndex--;
                PlayCurrentTrack();
            }
        }

        public void TogglePlayback()
        {
            if (IsPlaying) Pause();
            else Resume();

            PlaybackChanged?.Invoke();
        }

        public void ChangeVolume(double newVol)
        {
            newVol = Math.Clamp(newVol, 0.0, 1.0);

            if (Music.Volume == newVol) return;

            Music.Volume = newVol;
            PlaybackChanged?.Invoke();
        }

        public void ChangeMusic(int index)
        {
            if (index != _currentTrackIndex && index >= 0 && index < Playlist.Length)
            {
                _currentTrackIndex = index;
                PlayCurrentTrack();
            }
        }

        private void Pause()
        {
            Music.Pause();
            IsPlaying = false;
        }

        private void Resume()
        {
            Music.Play();
            IsPlaying = true;
        }

        private void Music_MediaEnded(object? sender, EventArgs e)
        {
            _currentTrackIndex++;
            if (_currentTrackIndex >= Playlist.Length)
            {
                Random.Shared.Shuffle(Playlist);
                _currentTrackIndex = 0;
            }

            PlayCurrentTrack();
        }

        private void PlayCurrentTrack()
        {
            Music.Open(new Uri(Playlist[_currentTrackIndex]));
            Music.Play();

            IsPlaying = true;
            PlaybackChanged?.Invoke();
        }


        private string[] LoadFromFile()
        {
            if (!Directory.Exists(AppPaths.MusicFolder)) Directory.CreateDirectory(AppPaths.MusicFolder);
            return Directory.GetFiles(AppPaths.MusicFolder, "*.mp3");
        }

        private async Task LoadFromSupabase()
        {

        }
    }
}
