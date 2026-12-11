using System;
using System.Collections.Generic;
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

namespace AstrumApp.Apps.Settings.MenuControls
{
    public partial class WinterUpdatePage : UserControl
    {
        public WinterUpdatePage()
        {
            InitializeComponent();

            Loaded += (s, e) => {
                SnowToggle.IsChecked = App.SettingsService.SnowEnabled;
                GarlandToggle.IsChecked = App.SettingsService.GarlandEnabled;
            };
        }

        private void MusicSettingsCard_MouseUp(object sender, MouseButtonEventArgs e)
        {
            App.Navigation.NavigatePage(Navigation.NavigationPage.MusicSettingsPage);
        }

        private void SnowToggle_Click(object sender, RoutedEventArgs e)
        {
            _ = App.SettingsService.SetSnowEnabled(SnowToggle.IsChecked ?? false);
        }

        private void GarlandToggle_Click(object sender, RoutedEventArgs e)
        {
            _ = App.SettingsService.SetGarlandEnabled(GarlandToggle.IsChecked ?? false);
            if (App.Current.MainWindow is MainWindow window)
                if (App.SettingsService.GarlandEnabled) window.ShowGarland();
                else window.HideGarland();
        }
    }
}
