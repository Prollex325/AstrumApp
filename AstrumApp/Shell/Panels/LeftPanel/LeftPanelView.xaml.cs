using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using AstrumApp.Core.Applications;
using AstrumApp.Shell;

namespace AstrumApp.Shell.Panels.LeftPanel
{
    public partial class LeftPanelView : UserControl
    {
        private enum States
        {
            Hidden,
            Preview,
            Navigation,
            Games
        }

        public event Action? LeftPanelClosed;

        public ObservableCollection<NavButton> Items { get; set; }
        private States state = States.Hidden;
        private bool _isTriggerBlocked;
        private readonly AppManager _appManager;

        internal LeftPanelView(AppManager manager)
        {
            InitializeComponent();

            _appManager = manager;

            Items = new ObservableCollection<NavButton>
            {
                new NavButton
                {
                    Title = "Параметры",
                    IconPath = "/Assets/icons/Navigator/setting-lines.png"
                },

                new NavButton
                {
                    Title = "Приложения",
                    IconPath = "/Assets/icons/Navigator/apps.png"
                },

                new NavButton
                {
                    Title = "Игры",
                    IconPath = "/Assets/icons/Navigator/games.png"
                }
            };

            DataContext = this;

            Loaded += (s, e) =>
            {
                LoadPuzzleGameStats();

                StarfallBestScoreText.Text = $"{App.SettingsService.StarfallBestScore}";

                _appManager.ActiveAppChanged += () =>
                {
                    ChangeTriggerState(_appManager.ActiveAppId != null);
                };
            };

            App.SettingsService.SettingsSaved += () =>
            {
                StarfallBestScoreText.Text = $"{App.SettingsService.StarfallBestScore}";
                LoadPuzzleGameStats();
            };
        }

        private void ChangeTriggerState(bool state)
        {
            _isTriggerBlocked = state;
            LeftPannelTrigger.Visibility = state ? Visibility.Collapsed : Visibility.Visible;
        }

        private void Trigger_MouseEnter(object sender, MouseEventArgs e)
        {
            if (!_isTriggerBlocked) ChangeState(States.Preview);
        }

        private void Trigger_MouseLeave(object sender, MouseEventArgs e)
        {
            //_isTriggerBlocked = false;
            ChangeState(States.Hidden);
        }

        private void LeftPanel_MouseEnter(object sender, MouseEventArgs e)
        {
            ChangeState(States.Navigation);
        }

        private async void LeftPanel_MouseLeave(object sender, MouseEventArgs e)
        {
            if (state != States.Games) ChangeState(States.Hidden);
        }

        private void GamesPanelContent_MouseLeave(object sender, MouseEventArgs e)
        {
            ChangeState(States.Hidden);
        }

        private void Border_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            ((Border)sender).Opacity = 0.7;
        }

        private async void Border_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            ((Border)sender).Opacity = 1;
            if (((Border)sender).Name == "SettingsButton")
            {
                ChangeTriggerState(true);
                ChangeState(States.Hidden, async () =>
                {
                    await _appManager.OpenAsync(BuiltInAppIds.Settings);
                });
            } else if (((Border)sender).Name == "GamesButton")
            {
                ChangeState(States.Games);
            }
        }

        private void PlayPuzzleButton_Click(object sender, RoutedEventArgs e)
        {
            if (App.Current.MainWindow is MainWindow mainWindow)
                ChangeState(States.Hidden, mainWindow.OpenPuzzle);
        }

        private void PlayStarfallButton_Click(object sender, RoutedEventArgs e)
        {
            if (App.Current.MainWindow is MainWindow mainWindow)
                ChangeState(States.Hidden, mainWindow.OpenStarfall);
        }

        private async void GamesBackButton_Click(object sender, RoutedEventArgs e)
        {
            ChangeState(States.Hidden);
            ChangeTriggerState(true);
        }   

        private void ChangeState(States newState, Action? onCompleted = null)
        {
            switch (newState)
            {
                case States.Hidden:
                    if (state != States.Hidden)
                    {
                        int duration = onCompleted != null ? 200 : 500;
                        if (state == States.Games)
                            LeftPanel_Moving(GamesPanelContent_Transform, -360, onCompleted, duration);
                        else
                            LeftPanel_Moving(NavigationPanelContent_Transform, -600, onCompleted, duration);

                        state = States.Hidden;
                    }
                    else
                    {
                        onCompleted?.Invoke();
                    }
                    break;
                case States.Preview:
                    LeftPanel_Moving(NavigationPanelContent_Transform, -320);
                    LeftPanel_Moving(GamesPanelContent_Transform, -360);
                    state = States.Preview;
                    break;

                case States.Navigation:
                    LeftPanel_Moving(NavigationPanelContent_Transform, -40);
                    LeftPanel_Moving(GamesPanelContent_Transform, -360);
                    state = States.Navigation;
                    break;

                case States.Games:
                    state = States.Games;

                    LeftPanel_Moving(NavigationPanelContent_Transform, -500);

                    LeftPanel_Moving(GamesPanelContent_Transform, 0);

                    break;
            }
        }

        private void LoadPuzzleGameStats()
        {
            int progress = App.SettingsService.CompletedLevels;
            PuzzleProgressText.Text = $"{progress} из 3";
            string[] passed =
            {
                    "Normal",
                    "Hard",
                    "Impossible"
                };

            for (int i = 0; i < 3; i++)
            {
                if (progress <= i) break;

                Border border = (Border)FindName($"PuzzleProgress{passed[i]}");
                border.Tag = "active";
            }
        }

        private void LeftPanel_Moving(TranslateTransform transform, double to, Action? onCompleted = null, int duration = 500)
        {
            DoubleAnimation animation = new DoubleAnimation
            {
                To = to,
                Duration = TimeSpan.FromMilliseconds(duration),
                EasingFunction = new CubicEase
                {
                    EasingMode = EasingMode.EaseOut
                }
            };

            animation.Completed += (s, e) =>
            {
                onCompleted?.Invoke();
            };

            transform.BeginAnimation(TranslateTransform.XProperty, animation);
        }
    }
    public class NavButton 
    {
        public string Title { get; set; } = "Упс.. не указано";
        public string IconPath { get; set; } = "/Assets/icons/default-icon.png";
    }
}
