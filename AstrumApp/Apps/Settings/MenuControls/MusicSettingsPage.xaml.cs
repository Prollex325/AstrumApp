using AstrumApp.Services;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace AstrumApp.Apps.Settings.MenuControls
{
    public partial class MusicSettingsPage : UserControl
    {
        private MusicService Music = App.MusicService;
        private bool _isUpdatingVolume = true;
        public MusicSettingsPage()
        {
            InitializeComponent(); 
            Music.PlaybackChanged += OnPlaybackChanged;
            Music.VolumeChanged += OnVolumeChanged;
            TracksList.SelectionChanged += OnTrackSelectionChanged;

            Loaded += (s, e) =>
            {
                //TracksList.ItemsSource = Music.Tracks;

                //TracksList.SelectedIndex = Music.CurrentTrackIndex;


                VolumeSlider.Value = App.SettingsService.MusicVolume;

                _isUpdatingVolume = false;
                VolumeText.Text = $"{VolumeSlider.Value * 100:F0}%";
            };
        }

        private void OnPlaybackChanged()
        {
            if (Music == null) return; 

            TrackName.Text = Music.CurrentTrack?.Title;
            TrackAuthor.Text = Music.CurrentTrack?.Author;

            PreviousTrackButton.IsEnabled = Music.CanPreviousTrack;
            NextTrackButton.IsEnabled = Music.CanNextTrack;

            PlaybackButton.Content = Music.IsPlaying
                ? "\uE769"  // Pause
                : "\uE768"; // Play
            
            MusicState.Text = Music.IsPlaying
                ? "СЕЙЧАС ИГРАЕТ"
                : "НА ПАУЗЕ";

            MusicState.Text = Music.CanPlay
                ? MusicState.Text
                : "МУЗЫКА ВЫКЛЮЧЕНА";

            MusicToggle.IsChecked = Music.CanPlay;

            VolumeSlider.Value = Music.Volume;

            TracksList.ItemsSource = Music.Playlist;
            TracksList.SelectedIndex = Music.CurrentTrackIndex;

            LicensesList.ItemsSource = App.MusicLibrary.TracksList;
        }

        private void OnVolumeChanged(double newValue) 
        {
            VolumeText.Text = $"{VolumeSlider.Value * 100:F0}%";
        }

        private void PreviousTrackButton_Click(object sender, RoutedEventArgs e)
        {
            Music.PreviousTrack();
        }

        private void ToggleButton_Click(object sender, RoutedEventArgs e)
        {
            Music.TogglePlayback();
        }

        private void NextTrackButton_Click(object sender, RoutedEventArgs e)
        {
            Music.NextTrack();
        }

        private void VolumeSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (_isUpdatingVolume) return;

            Music.ChangeVolume(e.NewValue);
            App.SettingsService.SetMusicVolume(e.NewValue);
        }

        private void OnTrackSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            int index = TracksList.SelectedIndex;

            if (index < 0 || index == Music.CurrentTrackIndex) return;

            Music.ChangeMusic(index);
        }

        private void MusicToggle_Click(object sender, RoutedEventArgs e)
        {
            _ = App.SettingsService.SetMusicEnabled(MusicToggle.IsChecked ?? false);
        }

        private void Link_RequestNavigate(object sender, RequestNavigateEventArgs e)
        {
            if (e.Uri.Scheme != Uri.UriSchemeHttps &&
                e.Uri.Scheme != Uri.UriSchemeHttp)
                return;

            Process.Start(new ProcessStartInfo
            {
                FileName = e.Uri.AbsoluteUri,
                UseShellExecute = true
            });

            e.Handled = true;
        }
    }
}
