using AstrumApp.Core.Applications;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace AstrumApp.Shell
{
    public partial class SettingsTestApp : UserControl, IAppLifecycle
    {
        private readonly TextBlock text;
        private readonly IAppContext _context;
        public SettingsTestApp(IAppContext context)
        {
            InitializeComponent();

            _context = context;

            Debug.WriteLine("Test: Constructor");

            text = new()
            {
                Text = "SECOND APP",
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
