using System.Windows;
using System.Windows.Media;
using System.Windows.Controls;
using AstrumApp.Core.Applications;

namespace AstrumApp.Shell
{
    public partial class TestUserControl : UserControl
    {
        private readonly IAppContext _context;
        private readonly TextBlock text;
        public TestUserControl(IAppContext context)
        {
            InitializeComponent();

            _context = context;


            text = new()
            {
                Text = "NEW APP",
                FontFamily = new("Segoe UI"),
                FontSize = 48,
                Foreground = Brushes.Red,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Top
            };

            Main.Children.Add(text);
        }

        public void GoHome_Click(object sender, RoutedEventArgs e)
        {
            _context.GoHome();
            Main.Children.Remove(text);
        }

        public void Close_Click(object sender, RoutedEventArgs e)
        {
            _context.Close();
        }

        public void NewApp_Click(object sender, RoutedEventArgs e)
        {
            _context.Open(BuiltInAppIds.Settings);
        }
    }
}
