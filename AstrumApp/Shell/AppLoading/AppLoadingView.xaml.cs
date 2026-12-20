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

namespace AstrumApp.Shell.AppLoading
{
    public partial class AppLoadingView : UserControl
    {
        public AppLoadingView()
        {
            InitializeComponent();
        }

        public void SetAppInfo(string name, string iconPath)
        {
            AppName.Text = name;
            Debug.WriteLine(iconPath);
            AppIcon.Source = new BitmapImage(new Uri($"pack://application:,,,{iconPath}", UriKind.Absolute)); ;
        }
    }
}
