using ICSharpCode.AvalonEdit.Document;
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

namespace AstrumApp.Controls.Seasonal
{
    public partial class OrnamentControl : UserControl
    {

        public OrnamentControl()
        {
            InitializeComponent();
        }

        public static readonly DependencyProperty OrnamentTypeProperty = DependencyProperty.Register(
               nameof(OrnamentType),
               typeof(OrnamentType),
               typeof(OrnamentControl),
               new PropertyMetadata(OrnamentType.Red, OnOrnamentTypeChanged));

        public OrnamentType OrnamentType
        {
            get => (OrnamentType)GetValue(OrnamentTypeProperty);
            set => SetValue(OrnamentTypeProperty, value);
        }
        private static void OnOrnamentTypeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is OrnamentControl control && e.NewValue is OrnamentType type)
            {
                control.ApplyOrnamentStyle(type);
            }
        }


        private void ApplyOrnamentStyle(OrnamentType type)
        {
            bool isStar = type == OrnamentType.Star;

            BallVisual.Visibility = isStar
                ? Visibility.Collapsed
                : Visibility.Visible;

            StarVisual.Visibility = isStar
                ? Visibility.Visible
                : Visibility.Collapsed;

            Width = isStar ? 28 : 18;
            Height = isStar ? 28 : 22;

            if (isStar) return;

            string prefix = type switch
            {
                OrnamentType.Red => "Red",
                OrnamentType.Blue => "Blue",
                OrnamentType.Gold => "Gold",
                _ => "Red"
            };

            Resources["OrnamentBodyBrush"] =
                Resources[$"{prefix}OrnamentBodyBrush"];

            Resources["OrnamentStrokeBrush"] =
                Resources[$"{prefix}OrnamentStrokeBrush"];

            Resources["OrnamentStarBrush"] =
                Resources[$"{prefix}OrnamentStarBrush"];
        }
    }
}
