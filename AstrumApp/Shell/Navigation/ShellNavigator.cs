using AstrumApp.Shell.AppLoading;
using AstrumApp.Shell.Desktop;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;

namespace AstrumApp.Shell.Navigation
{
    internal class ShellNavigator
    {
        private readonly ContentControl _host;
        private readonly ContentControl _loadingHost;
        private readonly AppLoadingView _loadingView = new();
        private readonly DesktopView desktopView = new();

        public ShellNavigator(ContentControl host,ContentControl loadingHost)
        {
            _host = host;
            _loadingHost = loadingHost;
            _loadingHost.Content = _loadingView;
        }

        public void NavigateTo(UserControl view)
        {
            _host.Content = view;
        }

        public void GoHome()
        {
            NavigateTo(desktopView);
        }

        public async Task ShowAppLoadingAsync(string name, string icon)
        {
            _loadingView.SetAppInfo(name, icon);

            _loadingHost.Opacity = 0;
            _loadingHost.Visibility = Visibility.Visible;

            await AnimateOpacityAsync(_loadingHost, 0, 1, 200);
        }

        public async Task HideAppLoadingAsync()
        {
            await AnimateOpacityAsync(_loadingHost, 1, 0, 250);

            _loadingHost.Visibility = Visibility.Collapsed;
        }

        private Task AnimateOpacityAsync(UIElement element, double from, double to, int duration)
        {
            var completion = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);

            var animation = new DoubleAnimation
            {
                From = from,
                To = to,
                Duration = TimeSpan.FromMilliseconds(duration),
                EasingFunction = new CubicEase
                {
                    EasingMode = EasingMode.EaseOut
                },
                FillBehavior = FillBehavior.Stop
            };

            animation.Completed += (_, _) =>
            {
                element.Opacity = to;
                completion.TrySetResult(true);
            };

            element.BeginAnimation(UIElement.OpacityProperty, animation);

            return completion.Task;
        }
    }
}
