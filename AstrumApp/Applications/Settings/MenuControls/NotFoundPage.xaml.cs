using System.Windows.Controls;
using System.Windows.Input;

namespace AstrumApp.Applications.Settings.MenuControls
{
    public partial class NotFoundPage : UserControl
    {
        public NotFoundPage()
        {
            InitializeComponent();
        }

        private void Grid_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            App.Navigation.Back();
        }
    }
}
