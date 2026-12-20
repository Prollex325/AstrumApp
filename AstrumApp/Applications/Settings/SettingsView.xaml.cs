using AstrumApp.Applications.Settings.Navigation;
using AstrumApp.Core.Applications;
using AstrumApp.Shell;
using System.Diagnostics;
using System.Windows.Controls;
using System.Windows.Input;

namespace AstrumApp.Applications.Settings
{
    public partial class SettingsView : UserControl, IAppLifecycle
    {
        private readonly IAppContext _context;
        public SettingsView(IAppContext context)
        {
            InitializeComponent();

            _context = context;

            App.Navigation.Initialize(MenuPageHost, NavigationPage.Profile);
            OpenStartPage(NavigationPage.Profile);
        }
        
        public void OpenStartPage(NavigationPage startPage = NavigationPage.None)
        {
            if (startPage is not NavigationPage.None) App.Navigation.NavigateMenu(startPage);
        }

        private void CloseSettings_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            //App.Navigation.NavigateMenu(NavigationPage.NotFoundPage);
            //if (App.Current.MainWindow is MainWindow window) window.CloseSettings();
            _context.GoHome();
        }

        private void Settings_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            switch (e.ChangedButton)
            {
                case MouseButton.XButton1: // че то крашит приложение
                    App.Navigation.Back();
                    //e.Handled = true;
                    break;

                case MouseButton.XButton2:
                    App.Navigation.Forward();
                    //e.Handled = true;
                    break;
            }

            LeftPanelControl.MouseDownPreviewed();
        }

        public void OnActivated()
        {
            Debug.WriteLine("Test: OnActivated!");
        }

        public void OnDeactivated()
        {
            Debug.WriteLine("Test: OnDeactivated");
        }

        public void OnClosed()
        {
            Debug.WriteLine("Test: OnClosed");
        }
    }
}
