using System.Windows.Controls;
using System.Windows.Input;

namespace AstrumApp.Controls
{
    public partial class UserCard : UserControl
    {
        public event Action? Clicked;
        public UserCard()
        {
            InitializeComponent();
        }

        private void Border_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            ((Border)sender).Opacity = 0.5;
            Clicked?.Invoke();
            ((Border)sender).Opacity = 1;
        }

        private void Border_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            ((Border)sender).Opacity = 1;
        }
    }
}
