using AstrumApp.Shell.Desktop;
using System.Windows.Controls;

namespace AstrumApp.Shell.Navigation
{
    internal class ShellNavigator
    {
        private readonly ContentControl _host;
        private readonly DesktopView desktopView = new();

        public ShellNavigator(ContentControl host)
        {
            _host = host;
        }

        public void NavigateTo(UserControl view)
        {
            _host.Content = view;
        }

        public void GoHome()
        {
            NavigateTo(desktopView);
        }
    }
}
