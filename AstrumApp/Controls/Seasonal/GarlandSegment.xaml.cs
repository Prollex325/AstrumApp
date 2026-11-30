using ICSharpCode.AvalonEdit.Document;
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
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace AstrumApp.Controls.Seasonal
{
    internal class GarlandBulb
    {
        public Path Glass { get; set; } = new();
        public Ellipse Glow { get; set; } = new();
    }
    public partial class GarlandSegment : UserControl
    {
        public bool IsHighlighted { get; set; } = false;
        public GarlandMode Mode { get; set; } = GarlandMode.Lit;
        private static readonly RadialGradientBrush GlassBrush = CreateGlassBrush();
        private static readonly RadialGradientBrush GlowBrush = CreateGlowBrush();
        private static readonly LinearGradientBrush SocketBrush = CreateSocketBrush();
        private List<GarlandBulb> Bulbs = new();

        public GarlandSegment()
        {
            InitializeComponent();
        }

        public async Task TurnOn()
        {
            // Этап 1. Последовательное включение лампочек
            foreach (GarlandBulb bulb in Bulbs)
            {
                bulb.Glass.Fill = GlassBrush;
                bulb.Glow.Opacity = 1;

                DoubleAnimation animation = new DoubleAnimation
                {
                    From = 0,
                    To = 1,
                    Duration = TimeSpan.FromMilliseconds(150),
                    FillBehavior = FillBehavior.Stop
                };

                bulb.Glow.BeginAnimation(UIElement.OpacityProperty, animation);

                await Task.Delay(40);
            }

            // Дожидаемся включения последней лампочки
            //await Task.Delay(150);

            // Этап 2. Запуск обычного мерцания
            int counter = 0;

            foreach (GarlandBulb bulb in Bulbs)
            {
                bool isEven = counter % 2 == 0;

                AnimateOpacity(bulb.Glass, isEven, 0.65);
                AnimateOpacity(bulb.Glow, isEven, 0.05);

                counter++;
            }

            Mode = GarlandMode.Lit;
        }

        public void ChangeHighlight(bool value)
        {
            IsHighlighted = value;

            DoubleAnimation animation = new DoubleAnimation
            {
                To = IsHighlighted ? 1 : 0.4,
                Duration = TimeSpan.FromMilliseconds(100)
            };

            SegmentCanvas.BeginAnimation(UIElement.OpacityProperty, animation);
        }

        private void GarlandSegment_Loaded(object sender, RoutedEventArgs e)
        {
            if (SegmentCanvas.ActualWidth <= 0)
                return;

            if (SegmentCanvas.Children.Count > 1)
                return;
            SegmentCanvas.Opacity = 1;
            if (Mode == GarlandMode.Placeholder)
            {
                GarlandWire.Stroke = Brushes.White;
                GarlandWire.StrokeThickness = 1.5;
                GarlandWire.StrokeDashArray = new DoubleCollection { 4, 4 };
                SegmentCanvas.Opacity = 0.4;
            } else
            {
                SegmentCanvas.Cursor = Cursors.Hand;
            }

            double width = SegmentCanvas.ActualWidth;
            int bulbsPerSegment = 8;

            double segmentWidth = width;

            double startX = 0;
            double endX = segmentWidth;
            double middleX = segmentWidth / 2;

            Point p0 = new Point(startX, 1);
            Point p1 = new Point(middleX, 65);
            Point p2 = new Point(endX, 1);

            PathFigure figure = new PathFigure
            {
                StartPoint = p0
            };

            figure.Segments.Add(new QuadraticBezierSegment
            {
                Point1 = p1,
                Point2 = p2,
                IsStroked = true
            });

            for (int j = 0; j < bulbsPerSegment; j++)
            {
                double t = (j + 0.5) / bulbsPerSegment;

                Point result = GetBezierPoint(p0, p1, p2, t);

                CreateBulb(result, j);
            }

            PathGeometry geometry = new PathGeometry();
            geometry.Figures.Add(figure);

            GarlandWire.Data = geometry;
        }

        private static RadialGradientBrush CreateGlowBrush()
        {
            RadialGradientBrush brush = new RadialGradientBrush();

            brush.GradientStops.Add(new GradientStop(
                Color.FromArgb(204, 255, 214, 147), 0));

            brush.GradientStops.Add(new GradientStop(
                Color.FromArgb(102, 255, 190, 101), 0.3));

            brush.GradientStops.Add(new GradientStop(
                Color.FromArgb(30, 255, 168, 73), 0.65));

            brush.GradientStops.Add(new GradientStop(
                Color.FromArgb(0, 255, 168, 73), 1));

            brush.Freeze();

            return brush;
        }

        private static RadialGradientBrush CreateGlassBrush()
        {
            RadialGradientBrush brush = new RadialGradientBrush
            {
                GradientOrigin = new Point(0.4, 0.35)
            };

            brush.GradientStops.Add(new GradientStop(
                Colors.White, 0));

            brush.GradientStops.Add(new GradientStop(
                Color.FromRgb(255, 249, 232), 0.5));

            brush.GradientStops.Add(new GradientStop(
                Color.FromRgb(255, 228, 175), 0.8));

            brush.GradientStops.Add(new GradientStop(
                Color.FromRgb(255, 188, 96), 1));

            brush.Freeze();

            return brush;
        }

        private static LinearGradientBrush CreateSocketBrush()
        {
            LinearGradientBrush brush = new LinearGradientBrush
            {
                StartPoint = new Point(0, 0),
                EndPoint = new Point(1, 0)
            };

            brush.GradientStops.Add(new GradientStop(
                Color.FromRgb(41, 53, 47), 0));

            brush.GradientStops.Add(new GradientStop(
                Color.FromRgb(104, 121, 112), 0.5));

            brush.GradientStops.Add(new GradientStop(
                Color.FromRgb(41, 53, 47), 1));

            brush.Freeze();

            return brush;
        }

        private void CreateBulb(Point point, int num)
        {
            double scale = 0.75;

            Canvas bulb = new Canvas
            {
                Width = 24,
                Height = 28,
                IsHitTestVisible = false,
                ClipToBounds = false,
                RenderTransform = new ScaleTransform(scale, scale)
            };

            // Свечение
            Ellipse glow = new Ellipse
            {
                Width = 50,
                Height = 50,
                Fill = GlowBrush
            };

            // Цоколь
            Border socket = new Border
            {
                Width = 10,
                Height = 8,
                CornerRadius = new CornerRadius(2),
                Background = SocketBrush
            };

            // Колба
            Path glass = new Path
            {
                Data = Geometry.Parse(
                    "M 8,8 " +
                    "L 16,8 " +
                    "L 16,10 " +
                    "C 24,14 21,26 12,26 " +
                    "C 3,26 0,14 8,10 Z"),
                Fill = GlassBrush
            };

            // Позиционирование
            Canvas.SetLeft(glow, -13);
            Canvas.SetTop(glow, -7);

            Canvas.SetLeft(socket, 7);
            Canvas.SetTop(socket, 0);

            // Сборка
            if (Mode == GarlandMode.Placeholder)
            {
                Rectangle socketOutline = new Rectangle
                {
                    Width = 10,
                    Height = 8,

                    RadiusX = 2,
                    RadiusY = 2,

                    Stroke = Brushes.White,
                    StrokeThickness = 1.5,
                    StrokeDashArray = new DoubleCollection { 2, 2 }
                };

                Canvas.SetLeft(socketOutline, 7);
                Canvas.SetTop(socketOutline, 0);

                glass.Fill = Brushes.Transparent;
                glass.Stroke = Brushes.White;
                glass.StrokeThickness = 1.5;
                glass.StrokeDashArray = new DoubleCollection { 2, 2 };

                bulb.Children.Add(socketOutline);
                bulb.Children.Add(glass);
            }
            else
            {
                glow.Opacity = Mode == GarlandMode.Lit ? 1 : 0;
                bulb.Children.Add(glow);

                if (Mode == GarlandMode.Unlit)
                    glass.Fill = new SolidColorBrush(Color.FromRgb(145, 150, 145));

                bulb.Children.Add(socket);
                bulb.Children.Add(glass);
            }

            // Размещение на проводе
            Canvas.SetLeft(bulb, point.X - bulb.Width * scale / 2);
            Canvas.SetTop(bulb, point.Y);

            SegmentCanvas.Children.Add(bulb);

            // Анимация только включённой гирлянды
            if (Mode == GarlandMode.Lit)
            {
                bool isEven = num % 2 == 0;

                AnimateOpacity(glass, isEven, 0.65);
                AnimateOpacity(glow, isEven, 0.05);
            }

            if (Mode != GarlandMode.Placeholder)
                Bulbs.Add(new GarlandBulb { Glass = glass, Glow = glow });
        }

        private void AnimateOpacity(UIElement element, bool isEven, double minOpacity)
        {
            DoubleAnimation animation = new DoubleAnimation
            {
                From = isEven ? 1 : minOpacity,
                To = isEven ? minOpacity : 1,

                Duration = TimeSpan.FromMilliseconds(500),
                AutoReverse = true,
                RepeatBehavior = RepeatBehavior.Forever,

                EasingFunction = new SineEase
                {
                    EasingMode = EasingMode.EaseInOut
                }
            };

            element.BeginAnimation(UIElement.OpacityProperty, animation);
        }

        private Point GetBezierPoint(Point p0, Point p1, Point p2, double t)
        {
            double u = 1 - t;

            double x = u * u * p0.X + 2 * u * t * p1.X + t * t * p2.X;

            double y = u * u * p0.Y + 2 * u * t * p1.Y + t * t * p2.Y;

            return new Point(x, y);
        }
    }
}
