using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace AstrumApp.Shell.Desktop
{
    public partial class DesktopView : UserControl
    {

        DispatcherTimer clock = new DispatcherTimer();

        public DesktopView()
        {
            InitializeComponent();

            clock.Tick += Clock_Tick;
            clock.Interval = TimeSpan.FromSeconds(1);

            Loaded += (s, e) => { clock.Start(); };
            Unloaded += (s, e) => { clock.Stop(); };
        }

        public void HideCLockAndDate()
        {
            DoubleAnimation animation = new DoubleAnimation
            {
                From = 1,
                To = 0,
                Duration = TimeSpan.FromMilliseconds(150),
            };

            Clock.BeginAnimation(UIElement.OpacityProperty, animation);
            Date.BeginAnimation(UIElement.OpacityProperty, animation);
        }

        public void ShowCLockAndDate()
        {
            DoubleAnimation animation = new DoubleAnimation
            {
                From = 0,
                To = 1,
                Duration = TimeSpan.FromMilliseconds(150)
            };

            Clock.BeginAnimation(UIElement.OpacityProperty, animation);
            Date.BeginAnimation(UIElement.OpacityProperty, animation);
        }

        private void Clock_Tick(object? sender, EventArgs e)
        {
            DateTime now = DateTime.Now;
            Clock.Text = now.ToString("HH:mm");
            Date.Text = now.ToString("dddd, d MMMM");
        }
    }
}
