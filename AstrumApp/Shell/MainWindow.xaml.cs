using AstrumApp.Shell.Panels.LeftPanel;
using AstrumApp.Core.Applications;
using AstrumApp.Shell.Desktop;
using AstrumApp.Shell.Navigation;
using AstrumApp.Shell.AppLoading;
using System.Windows;

namespace AstrumApp.Shell
{
    public partial class MainWindow : Window
    {
        private readonly ShellNavigator _navigator;
        private readonly AppManager _appManager;
        public MainWindow()
        {
            InitializeComponent();

            ContentHost.Content = new DesktopView();

            _navigator = new(ContentHost, AppLoadingHost);
            _appManager = new(_navigator);

            LeftPanelHost.Content = new LeftPanelView(_appManager);
        }

        private async void Button_Click(object sender, RoutedEventArgs e)
        {
            await _appManager.OpenAsync(BuiltInAppIds.Test);
        }
    }
}
