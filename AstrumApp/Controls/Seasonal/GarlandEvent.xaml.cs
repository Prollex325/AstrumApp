using SharpVectors.Polynomials;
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
using System.Windows.Threading;

namespace AstrumApp.Controls.Seasonal
{
    public class GarlandSlot
    {
        public GarlandSegment Placeholder { get; }

        public bool IsOccupied { get; set; }
        public GarlandSegment InstalledSegment { get; set; } = new();

        public GarlandSlot(GarlandSegment placeholder)
        {
            Placeholder = placeholder;
        }
    }

    public partial class GarlandEvent : UserControl
    {
        private Point _startMouse;
        private Point _startCoords;
        private bool _drag;
        private readonly List<GarlandSlot> _slots = new();
        private GarlandSlot? targetedSlot;
        private GarlandSegment Segment;
        private List<Point> points = [new(250, 300), new(563, 300), new(250, 385), new(563, 385)];
        private bool _segmentsInitialized;

        public GarlandEvent()
        {
            InitializeComponent();

            foreach (GarlandSegment segment in PlaceholderGrid.Children)
            {
                _slots.Add(new GarlandSlot(segment));
            }
        }

        public void InitializeSegments()
        {
            if (_segmentsInitialized)
                return;

            var placeholder = (GarlandSegment)PlaceholderGrid.Children[0];

            double width = placeholder.ActualWidth;
            double height = placeholder.ActualHeight;

            if (width <= 0 || height <= 0)
                return;

            foreach (Point point in points)
            {
                CreateSegment(point.X, point.Y, width, height);
            }

            _segmentsInitialized = true;
        }

        private void Segment_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (sender is not GarlandSegment) return;

            _drag = true;
            _startMouse = e.GetPosition(null);

            Segment = (GarlandSegment)sender;

            Segment.Cursor = Cursors.Hand;

            _startCoords = new Point
            {
                X = Canvas.GetLeft(Segment),
                Y = Canvas.GetTop(Segment)
            };

            Mouse.Capture((UIElement)sender);
        }
        private void Segment_MouseMove(object sender, MouseEventArgs e)
        {
            if (!_drag) return;

            var pos = e.GetPosition(null);

            double deltaX = pos.X - _startMouse.X;
            double newX = _startCoords.X + deltaX;

            double deltaY = pos.Y - _startMouse.Y;
            double newY = _startCoords.Y + deltaY;

            if (newX > 0 && newX < EventField.ActualWidth - Segment.ActualWidth)
                Canvas.SetLeft(Segment, newX);

            if (newY > 0 && newY < EventField.ActualHeight - Segment.ActualHeight)
                Canvas.SetTop(Segment, newY);

            var freeSlots = _slots.Where(slot => !slot.IsOccupied);

            double draggingX = Canvas.GetLeft(Segment);
            double draggingY = Canvas.GetTop(Segment);

            GarlandSlot? minSlot = null;
            double minDist = 2000;

            foreach (GarlandSlot slot in freeSlots)
            {
                Point slotPoint = slot.Placeholder.TranslatePoint(new(0, 0), EventField);
                double slotX = slotPoint.X, slotY = slotPoint.Y;

                double distance = Math.Sqrt(Math.Pow(draggingX - slotX, 2) + Math.Pow(draggingY - slotY, 2));
                if (minDist > distance && draggingY < 55)
                {
                    minDist = distance;
                    minSlot = slot;
                }
            }

            foreach (GarlandSlot slot in freeSlots)
            {
                slot.Placeholder.ChangeHighlight(slot == minSlot);
            }

            targetedSlot = minSlot;
        }
        private async void Segment_MouseUp(object sender, MouseButtonEventArgs e)
        {
            _drag = false;
            Mouse.Capture(null);
            var currentSlot = targetedSlot;
            var currentSegment = Segment;

            if (currentSlot != null)
            {
                currentSlot.IsOccupied = true;
                currentSlot.Placeholder.Visibility = Visibility.Hidden;

                Point slotPoint = currentSlot.Placeholder.TranslatePoint(new(0, 0), EventField);

                DoubleAnimation animationX = new DoubleAnimation
                {
                    To = slotPoint.X,
                    Duration = TimeSpan.FromMilliseconds(250),
                    EasingFunction = new CubicEase
                    {
                        EasingMode = EasingMode.EaseOut
                    }
                };

                DoubleAnimation animationY = new DoubleAnimation
                {
                    To = slotPoint.Y,
                    Duration = TimeSpan.FromMilliseconds(250),
                    EasingFunction = new CubicEase
                    {
                        EasingMode = EasingMode.EaseOut
                    }
                };

                animationY.Completed += (s, e) =>
                {
                    Canvas.SetLeft(currentSegment, slotPoint.X);
                    Canvas.SetTop(currentSegment, slotPoint.Y);

                    if (currentSlot != null) currentSlot.InstalledSegment = currentSegment;

                    currentSegment.BeginAnimation(Canvas.LeftProperty, null);
                    currentSegment.BeginAnimation(Canvas.TopProperty, null);
                };

                currentSegment.IsHitTestVisible = false;
                currentSegment.Cursor = Cursors.Arrow;

                currentSegment.BeginAnimation(Canvas.LeftProperty, animationX);
                currentSegment.BeginAnimation(Canvas.TopProperty, animationY);
            } else
            {
                Point slotPoint = _startCoords;

                DoubleAnimation animationX = new DoubleAnimation
                {
                    To = slotPoint.X,
                    Duration = TimeSpan.FromMilliseconds(250),
                    EasingFunction = new CubicEase
                    {
                        EasingMode = EasingMode.EaseOut
                    }
                };

                DoubleAnimation animationY = new DoubleAnimation
                {
                    To = slotPoint.Y,
                    Duration = TimeSpan.FromMilliseconds(250),
                    EasingFunction = new CubicEase
                    {
                        EasingMode = EasingMode.EaseOut
                    }
                };

                animationY.Completed += (s, e) =>
                {
                    Canvas.SetLeft(currentSegment, slotPoint.X);
                    Canvas.SetTop(currentSegment, slotPoint.Y);

                    currentSegment.BeginAnimation(Canvas.LeftProperty, null);
                    currentSegment.BeginAnimation(Canvas.TopProperty, null);
                };

                currentSegment.IsHitTestVisible = true;

                currentSegment.BeginAnimation(Canvas.LeftProperty, animationX);
                currentSegment.BeginAnimation(Canvas.TopProperty, animationY);
            }

            var freeSlots = _slots.Where(slot => !slot.IsOccupied);
            if (freeSlots.FirstOrDefault() == null)
            {
                DoubleAnimation animation = new DoubleAnimation
                {
                    From = 0,
                    To = 1,
                    Duration = TimeSpan.FromMilliseconds(250),
                    BeginTime = TimeSpan.FromMilliseconds(100),
                };

                animation.Completed += async (s, e) =>
                {
                    await Task.Delay(100);

                    StartHintAnimation();
                };

                TurnOnBox.Visibility = Visibility.Visible;

                TurnOnBox.BeginAnimation(UIElement.OpacityProperty, animation);
            }
        }

        private GarlandSegment CreateSegment(double x, double y, double width, double height)
        {
            GarlandSegment segment = new()
            {
                Mode = GarlandMode.Unlit,
                Width = width,
                Height = height
            };

            segment.MouseLeftButtonDown += Segment_MouseDown;
            segment.MouseLeftButtonUp += Segment_MouseUp;
            segment.MouseMove += Segment_MouseMove;

            Canvas.SetLeft(segment, x);
            Canvas.SetTop(segment, y);

            EventField.Children.Add(segment);

            return segment;
        }

        private async void TurnOnGarland(object sender, RoutedEventArgs e)
        {
            StopHintAnimation();
            TurnOnButton.IsEnabled = false;

            foreach (GarlandSlot slot in _slots)
            {
                if (slot.InstalledSegment != null)
                    await slot.InstalledSegment.TurnOn();
            }

            DoubleAnimation animation = new DoubleAnimation
            {
                From = 1,
                To = 0,
                Duration = TimeSpan.FromMilliseconds(250),
                BeginTime = TimeSpan.FromMilliseconds(300),
            };
            animation.Completed += (s, e) =>
            {
                TurnOnBox.Visibility = Visibility.Collapsed;
                App.WinterUpdateCoordinator.CompleteGameplay();
            };

            TurnOnBox.BeginAnimation(UIElement.OpacityProperty, animation);
        }

        private void StartHintAnimation()
        {
            var animation = (Storyboard)TurnOnHint.Resources["HintAnimation"];
            animation.Begin(TurnOnHint, true);
        }

        private void StopHintAnimation()
        {
            var animation = (Storyboard)TurnOnHint.Resources["HintAnimation"];
            animation.Remove(TurnOnHint);
        }
    }
}
