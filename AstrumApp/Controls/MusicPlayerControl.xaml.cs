using AstrumApp.Services;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace AstrumApp.Controls
{
    public partial class MusicPlayerControl : UserControl
    {
        private MusicService Music = App.MusicService;
        public MusicPlayerControl()
        {
            InitializeComponent();

            Loaded += async (s, e) =>
            {
                await Task.Delay(1000);
                CloseMusicPlayer();
            };

            Music.PlaybackChanged += OnPlaybackChanged;
        }

        private void OnPlaybackChanged()
        {
            TrackName.Text = Music.CurrentTrack;

            PreviousTrackButton.IsEnabled = Music.CanPreviousTrack;
            NextTrackButton.IsEnabled = Music.CanNextTrack;

            PlaybackButton.Content = App.MusicService.IsPlaying
                ? "\uE769"  // Pause
                : "\uE768"; // Play
            MusicState.Text = App.MusicService.IsPlaying
                ? "СЕЙЧАС ИГРАЕТ"
                : "НА ПАУЗЕ";

            VolumeSlider.Value = Music.Volume;
        }

        private void Trigger_MouseEnter(object sender, MouseEventArgs e)
        {
            OpenMusicPlayer();
        }

        private async void Trigger_MouseLeave(object sender, MouseEventArgs e)
        {
            await Task.Delay(200);

            if (MusicPlayer.IsMouseOver || Trigger.IsMouseOver) return;

            CloseMusicPlayer();
        }

        private async void MusicPlayer_MouseLeave(object sender, MouseEventArgs e)
        {
            await Task.Delay(200);

            if (MusicPlayer.IsMouseOver || Trigger.IsMouseOver) return;

            CloseMusicPlayer();
        }

        private void OpenMusicPlayer()
        {
            var transform = MusicPlayer.RenderTransform as TranslateTransform;

            DoubleAnimation animation = new DoubleAnimation
            {
                To = 0,
                Duration = TimeSpan.FromMilliseconds(400),
                EasingFunction = new CubicEase
                {
                    EasingMode = EasingMode.EaseOut
                }
            };

            transform?.BeginAnimation(TranslateTransform.YProperty, animation);
        }

        private void CloseMusicPlayer()
        {
            var transform = MusicPlayer.RenderTransform as TranslateTransform;

            DoubleAnimation animation = new DoubleAnimation
            {
                To = 200,
                Duration = TimeSpan.FromMilliseconds(350),
                EasingFunction = new CubicEase
                {
                    EasingMode = EasingMode.EaseInOut
                }
            };

            transform?.BeginAnimation(TranslateTransform.YProperty, animation);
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
            Music.ChangeVolume(e.NewValue);
        }
    }
}
