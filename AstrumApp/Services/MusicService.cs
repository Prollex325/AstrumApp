using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Text;
using System.Windows.Media;
using System.Runtime.InteropServices;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
using System.Diagnostics;

namespace AstrumApp.Services
{
    public class TrackInfo
    {
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public string License { get; set; } = string.Empty;
        public string SourceUrl { get; set; } = string.Empty;
    }

    public class MusicService
    {
        public bool HasTracks => Playlist.Count > 0;
        public bool IsPlaying { get; private set; } = false;
        public bool CanNextTrack => _currentTrackIndex + 1 < Playlist.Count;
        public bool CanPreviousTrack => HasTracks && _currentTrackIndex > 0;
        public double Volume => Music.Volume;
        public bool CanPlay => App.SettingsService.MusicEnabled && HasTracks;

        public LocalMusicTrack? CurrentTrack =>
            _currentTrackIndex >= 0 && _currentTrackIndex < Playlist.Count
                ? Playlist[_currentTrackIndex]
                : null;

        public ObservableCollection<TrackInfo> Tracks { get; private set; } = new();
        public List<LocalMusicTrack> Playlist { get; set; } = new();
        public int CurrentTrackIndex => _currentTrackIndex;

        public event Action? PlaybackChanged;
        public event Action<double>? VolumeChanged;

        private MediaPlayer Music { get; set; } = new();
        private int _currentTrackIndex = 0;
        private bool _musicEnabled;

        public void Initialize()
        {
            App.SettingsService.SettingsSaved += OnSettingsChanged;
            _musicEnabled = App.SettingsService.MusicEnabled;

            Music.Volume = App.SettingsService.MusicVolume;
            Music.MediaEnded += Music_MediaEnded;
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
            if (!CanPlay) return;

            if (IsPlaying) Pause();
            else Resume();

            PlaybackChanged?.Invoke();
        }

        public void ChangeVolume(double newVol)
        {
            newVol = Math.Clamp(newVol, 0.0, 1.0);

            if (Music.Volume == newVol) return;

            Music.Volume = newVol;

            VolumeChanged?.Invoke(newVol);
        }
     
        public void ChangeMusic(int index)
        {
            if (index != _currentTrackIndex && index >= 0 && index < Playlist.Count)
            {
                _currentTrackIndex = index;
                PlayCurrentTrack();
            }
        }

        public void SetPlaylist(List<LocalMusicTrack> localMusicTracks)
        {
            Playlist = localMusicTracks;

            _currentTrackIndex = 0;

            Random.Shared.Shuffle(CollectionsMarshal.AsSpan(Playlist));

            if (HasTracks)
                PlayCurrentTrack();
        }

        public void CloseMusic()
        {
            Music.Close();
            IsPlaying = false;
        }

        private void PlayCurrentTrack()
        {
            Music.IsMuted = true;
            Music.Open(new Uri(Playlist[_currentTrackIndex].LocalPath));

            if (CanPlay)
            {
                Music.IsMuted = false;
                Music.Play();

                IsPlaying = true;
            }

            PlaybackChanged?.Invoke();
        }

        private void Pause()
        {
            Music.Pause();
            IsPlaying = false;
        }

        private void Resume()
        {
            if (!CanPlay) return;

            Music.Play();
            IsPlaying = true;
        }

        private void Music_MediaEnded(object? sender, EventArgs e)
        {
            _currentTrackIndex++;
            if (_currentTrackIndex >= Playlist.Count)
            {
                Random.Shared.Shuffle(CollectionsMarshal.AsSpan(Playlist));
                _currentTrackIndex = 0;
            }

            PlayCurrentTrack();
        }

        private void OnSettingsChanged()
        {
            bool enabled = App.SettingsService.MusicEnabled;

            if (_musicEnabled == enabled) return;

            _musicEnabled = enabled;
            Music.IsMuted = !enabled;

            if (!CanPlay && IsPlaying)
                Pause();
            else if (CanPlay && !IsPlaying)
                Resume();

            PlaybackChanged?.Invoke();  
        }
    }
}
