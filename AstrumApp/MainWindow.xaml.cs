using AstrumApp.Apps.Authentication;
using AstrumApp.Apps.Settings;
using AstrumApp.Controls;
using AstrumApp.Controls.Seasonal;
using AstrumApp.Services;
using AstrumApp.Services.Updates;
using AstrumApp.Views;
using SharpVectors.Dom;
using Superpower.Model;
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;
using System.Windows.Threading;
using static System.Windows.Forms.AxHost;
using static System.Windows.Media.MediaPlayer;
using SettingsPage = AstrumApp.Apps.Settings.Navigation.NavigationPage;
using AuthPage = AstrumApp.Apps.Authentication.NavigationPage;
using AstrumApp.Models;
using AstrumApp.Games.AstriPuzzle;
using AstrumApp.Games.AstriStarfall;

//TODO : консоль разработчика

//TODO : возможно устройства <-- Пока не надо
//TODO : придумать как закрывать окно в приложении и подумать над ядром <-- Пока не надо

//TODO : опустить сервис навигации до уровня приложения настроек

//TODO : сделайть сначала смену аккаунта а потом блокировку сессии
    
namespace AstrumApp
{
    public partial class MainWindow : Window
    {
        public AstriControl Astri => AstriControl;
        public WinterTreeControl WinterTree => WinterTreeControl;
        private DesktopWidget? widget;

        private bool _startupStarted;

        private StartupCoordinator? coordinator;
        private MainAuthWindow? authWindow;
        private MainSettingsPage settingsPage;
        private AstriPuzzleView puzzleGame;
        private AstriStarfallView starfallGame;
        private bool _isClosing;
        private bool _canClose;

        public MainWindow()
        {
            InitializeComponent();

            ContentRendered += (s, e) =>
            {
                Dispatcher.BeginInvoke(() =>
                {
                    UseLayoutRounding = false;
                    UseLayoutRounding = true;

                }, DispatcherPriority.Background); // чтоб мыла не было
            };

            Loaded += async (s, e) =>
            {
                /*Dispatcher.BeginInvoke(new Action(() =>
                {
                    widget = new DesktopWidget();
                    widget.Show();
                }));*/

                App.MusicService.Initialize();

                _ = App.MusicLibrary.InitializeAsync();

                await MainWindow_ContentRendered(new(), new());

                _ = App.MusicLibrary.GetTracks();

                await App.WinterUpdateCoordinator.LoadGifts();
            };

            _ = App.WinterUpdateCoordinator.Initialize();

            LockScreenControl.Unlocked += UnlockSession;
            LockScreenControl.Locked += CloseSettings;

            LockScreenControl.Lock();

            coordinator = new(StartupView, WelcomeView);

            authWindow = new MainAuthWindow();
            settingsPage = new MainSettingsPage();
            puzzleGame = new AstriPuzzleView();
            starfallGame = new AstriStarfallView();

            //ContentRendered += MainWindow_ContentRendered;
#if DEBUG
            CloseStartupView();
            UnlockSession();
                //OpenSettings();
            #endif
        }

        public void ShowTree()
        {
            _ = WinterTreeControl.Show();
        }
        public void HideTree()
        {
            WinterTreeControl.Hide();
        }

        public void StartGarlandEvent()
        {
            GarlandEventControl.Visibility = Visibility.Visible;
            GarlandEventControl.UpdateLayout();
            GarlandEventControl.InitializeSegments();
        }

        public void StartEvent()
        {
            LeftPanelControl.Visibility = Visibility.Collapsed;
            RightPanelControl.Visibility = Visibility.Collapsed;
            NewsControl.Visibility = Visibility.Collapsed;

            DesktopControl.HideCLockAndDate();
        }

        public void OpenStarfall()
        {
            starfallGame.Open();
            OpenApp(starfallGame);
        }

        public void CloseStarfall()
        {
            CloseApp();
        }

        public void OpenPuzzle()
        {
            puzzleGame.Start();
            OpenApp(puzzleGame);
        }

        public void ClosePuzzle()
        {
            CloseApp();
        }

        public void EndEvent()
        {
            LeftPanelControl.Visibility = Visibility.Visible;
            RightPanelControl.Visibility = Visibility.Visible;
            NewsControl.Visibility = Visibility.Visible;

            DesktopControl.ShowCLockAndDate();
        }

        public void ReplaceEventGarland()
        {
            GarlandControl.Visibility = Visibility.Visible;
            GarlandControl.Opacity = 1;

            GarlandEventControl.Visibility = Visibility.Collapsed;
        }

        public void OpenSettings(SettingsPage startPage = SettingsPage.None)
        {
            OpenApp(settingsPage);
            settingsPage.OpenStartPage(startPage);
        }

        public void CloseSettings()
        {
            CloseApp();
        }

        public void NavigateToMain(bool needsAuthFrameClearing = false)
        {
            if (needsAuthFrameClearing)
            {
                AuthFrame.Content = null;
                authWindow = null;
            }
        }

        public void NavigateToAuth(AuthPage page, string err = "")
        {
            if (!string.IsNullOrEmpty(err))
                App.Notifications.Show(err, CardTypes.Error);

            authWindow = new MainAuthWindow();

            AuthFrame.Content = authWindow;

            AuthFrame.Opacity = 0;
            AuthFrame.Visibility = Visibility.Visible;

            var animation = new DoubleAnimation
            {
                From = 0,
                To = 1,
                Duration = TimeSpan.FromMilliseconds(500),
                EasingFunction = new CubicEase
                {
                    EasingMode = EasingMode.EaseOut
                }
            };

            animation.Completed += (s, e) =>
            {
                MainFrame.Content = null;
                CloseSettings();
                LockSession();
            };

            AuthFrame.BeginAnimation(UIElement.OpacityProperty, animation);


            authWindow.SetStartPage(page);
        }

        public void CloseAuth()
        {
            authWindow?.CloseAuth();
        }

        public void NavigateToWelcome()
        {
            WelcomeView.Visibility = Visibility.Visible;
        }

        public void CloseStartupView()
        {
            StartupView.Visibility = Visibility.Collapsed;
        }

        public void CloseWelcomeView()
        {
            WelcomeView.Visibility = Visibility.Collapsed;

            App.SettingsService.Settings.OnboardingVersion = 1;
            _ = App.SettingsService.SaveAsync();
        }

        public void ShowBlackoutMask()
        {
            BlackoutMask.Opacity = 0;
            BlackoutMask.Visibility = Visibility.Visible;
            DoubleAnimation animation = new DoubleAnimation
            {
                From = 0,
                To = 0.5,
                Duration = TimeSpan.FromMilliseconds(300),
                EasingFunction = new QuadraticEase
                {
                    EasingMode = EasingMode.EaseInOut
                }
            };
            BlackoutMask.BeginAnimation(UIElement.OpacityProperty, animation);
        }

        public void HideBlackoutMask()
        {
            DoubleAnimation animation = new DoubleAnimation
            {
                From = 0.5,
                To = 0,
                Duration = TimeSpan.FromMilliseconds(300),
                EasingFunction = new QuadraticEase
                {
                    EasingMode = EasingMode.EaseInOut
                }
            };
            animation.Completed += (s, e) =>
            {
                BlackoutMask.Visibility = Visibility.Collapsed;
            };
            BlackoutMask.BeginAnimation(UIElement.OpacityProperty, animation);
        }

        public void LockInteraction()
        {
            IsEnabled = false;
        }

        public void UnlockInteraction()
        {
            IsEnabled = true;
        }

        public void LockSession()
        {
            LockScreenControl.Visibility = Visibility.Visible;
            LockScreenControl.Lock();
        }

        public void UnlockSession()
        {
            CheckForUpdates();
            LockScreenControl.Visibility = Visibility.Collapsed;

            DesktopControl.Visibility = Visibility.Visible;
            LeftPanelControl.Visibility = Visibility.Visible;
            NewsControl.Visibility = Visibility.Visible;

            _ = App.WinterUpdateCoordinator.ScheduleNextEvent(5);
        }

        public void ShowGarland()
        {
            GarlandControl.Opacity = 0;
            GarlandControl.Visibility = Visibility.Visible;

            DoubleAnimation animation = new DoubleAnimation
            {
                From = 0,
                To = 1,
                Duration = TimeSpan.FromMilliseconds(200),
                EasingFunction = new SineEase
                {
                    EasingMode = EasingMode.EaseInOut
                }
            };

            GarlandControl.BeginAnimation(UIElement.OpacityProperty, animation);
        }

        public void HideGarland()
        {
            GarlandControl.Visibility = Visibility.Collapsed;
            GarlandControl.Opacity = 0;
        }

        private async Task MainWindow_ContentRendered(object? sender, EventArgs e)
        {
            if (_startupStarted) return;
            _startupStarted = true;

            try
            {
                // Даём загрузочному экрану немного времени появиться
                await Task.Delay(200);

                if (coordinator == null) return;

                bool result = await coordinator.StartUpScenario();
                StartupView.StopAnims();

                if (!result)
                {
                    Close();
                }

                NewsControl.UpdateNews(new(), new());
                NewsControl.ActionRequested += ExecuteAnnouncementAction;
            }
            catch (Exception ex)
            {
                // Здесь обработка ошибки запуска
            }
        }

        private void OpenApp(object content)
        {
            MainFrame.Opacity = 0;
            MainFrame.Navigate(content);


            AnimateApp(true);
        }

        private void CloseApp()
        {
            AnimateApp(false);
        }

        private void AnimateApp(bool show)
        {
            var scale = new ScaleTransform(
                show ? 0.96 : 1,
                show ? 0.96 : 1);

            MainFrame.RenderTransformOrigin = new Point(0.5, 0.5);
            MainFrame.RenderTransform = scale;

            DoubleAnimation opacityAnimation = new()
            {
                To = show ? 1 : 0,
                Duration = TimeSpan.FromMilliseconds(250)
            };

            DoubleAnimation scaleAnimation = new()
            {
                To = show ? 1 : 0.96,
                Duration = TimeSpan.FromMilliseconds(250),
                EasingFunction = new CubicEase
                {
                    EasingMode = show
                        ? EasingMode.EaseOut
                        : EasingMode.EaseIn
                }
            };

            if (!show)
            {
                opacityAnimation.Completed += (s, e) =>
                {
                    MainFrame.Content = null;
                };
            }

            MainFrame.BeginAnimation(UIElement.OpacityProperty, opacityAnimation);

            scale.BeginAnimation(ScaleTransform.ScaleXProperty, scaleAnimation);
            scale.BeginAnimation(ScaleTransform.ScaleYProperty, scaleAnimation);
        }

        private void ExecuteAnnouncementAction(ActionTypes type, string parameter)
        {
            switch (type)
            {
                case ActionTypes.OpenUrl:
                    OpenUrl(parameter);
                    break;

                case ActionTypes.OpenUpdates:
                    OpenSettings(SettingsPage.UpdatesPage);
                    break;

                case ActionTypes.OpenApp:
                    OpenApp(parameter);
                    break;

                case ActionTypes.OpenDetails:
                    OpenDetails(parameter);
                    break;
            }
        }
        
        
        private void OpenUrl(string parameter)
        {
            if (!Uri.TryCreate(parameter, UriKind.Absolute, out var uri))
                return;

            if (uri.Scheme != Uri.UriSchemeHttps &&
                uri.Scheme != Uri.UriSchemeHttp)
                return;

            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = uri.AbsoluteUri,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Ошибка открытия ссылки: {ex.Message}");
            }
        }

        private void OpenDetails(string parameter)
        {

        }

        private void OpenApp(string parameter)
        {

        }

        private async void CheckForUpdates()
        {
            await App.Updates.CheckAsync();
            UpdateStatus status = App.Updates.Status;

            if (status is UpdateStatus.Available) App.Notifications.Show("Обновление доступно", CardTypes.Success);
            else if (status is UpdateStatus.ReadyToInstall) App.Notifications.Show("Обновление скачано", CardTypes.Success);
        }

        private void RightPanel_Moving()
        {
            DoubleAnimation animation = new DoubleAnimation
            {
                To = -20,
                Duration = TimeSpan.FromMilliseconds(400),
                EasingFunction = new QuadraticEase
                {
                    EasingMode = EasingMode.EaseOut
                }
            };
            var transform = RightPanelControl.RenderTransform as TranslateTransform;
            transform?.BeginAnimation(TranslateTransform.XProperty, animation);
        }

        private void UnLoad(object sender, RoutedEventArgs e)
        {
            widget?.Close();
        }

        private async void Window_Closing(object sender, CancelEventArgs e)
        {
            if (_canClose) return;

            e.Cancel = true;

            if (_isClosing) return;

            _isClosing = true;
            IsEnabled = false;

            try
            {
                await App.SettingsService.FlushAsync();

                Dispatcher.BeginInvoke(new Action(() =>
                {
                    _canClose = true;
                    Close();
                }));
            }
            catch (Exception ex)
            {
                _isClosing = false;
                IsEnabled = true;

                MessageBox.Show(ex.Message);
            }
        }
    }
}
