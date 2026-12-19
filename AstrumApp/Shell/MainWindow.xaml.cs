using System.Windows;
using AstrumApp.Core.Applications;
using AstrumApp.Shell.Desktop;
using AstrumApp.Shell.Navigation;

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
            _navigator = new(ContentHost);
            _appManager = new(_navigator);
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            _appManager.Open(BuiltInAppIds.Test);
        }
    }
}
