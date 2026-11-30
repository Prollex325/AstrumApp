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
    /*
 * TODO: Реализовать переход Unlit -> Lit
 *
 * 1. Доработать CreateBulb():
 *    - Создавать glow даже в режиме Unlit.
 *    - У выключенных лампочек glow.Opacity = 0.
 *    - Колба выключенной лампочки имеет тёмную заливку.
 *
 * 2. Создать коллекцию лампочек внутри GarlandSegment:
 *    - Хранить ссылки на glass и glow каждой лампочки.
 *    - Сохранять порядок лампочек слева направо.
 *
 * 3. Реализовать метод TurnOnAsync():
 *    - Плавно менять внешний вид колбы.
 *    - Плавно увеличивать Opacity свечения до 1.
 *    - Зажигать лампочки с задержкой 40-60 мс.
 *    - После включения запускать обычное мерцание.
 *    - Изменить Mode на Lit.
 *
 * 4. Доработать GarlandEvent:
 *    - После установки всех четырёх сегментов
 *      показывать кнопку включения гирлянды.
 *    - Зажигать сегменты слева направо независимо
 *      от порядка их установки.
 *
 * 5. После завершения включения:
 *    - Появление Астри с подарком.
 *    - Анимация открытия подарка.
 *    - Получение украшения через RPC.
 *    - Сохранение состояния завершённого события.
 *
 * ВАЖНО:
 * Не пересоздавать сегменты при включении!
 * Работать с уже существующими визуальными элементами.
 * Не смешивать логику мини-игры с GarlandSegment.
 */

    public partial class GarlandEvent : UserControl
    {
        private Point _startMouse;
        private Point _startCoords;
        private bool _drag;
        private readonly List<GarlandSlot> _slots = new();
        private GarlandSlot? targetedSlot;
        private GarlandSegment Segment;
        private List<Point> points = [new(250, 300), new(563, 300), new(250, 385), new(563, 385)];
        public GarlandEvent()
        {
            InitializeComponent();

            foreach (GarlandSegment segment in PlaceholderGrid.Children)
            {
                _slots.Add(new GarlandSlot(segment));
            }

            foreach (Point point in points)
            {
                CreateSegment(point.X, point.Y);
            }
        }

        private void Segment_MouseDown(object sender, MouseButtonEventArgs e)
        {
            _drag = true;
            _startMouse = e.GetPosition(null);

            if (sender is not GarlandSegment) return;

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

            if (targetedSlot != null)
            {
                targetedSlot.IsOccupied = true;
                targetedSlot.Placeholder.Visibility = Visibility.Hidden;

                Point slotPoint = targetedSlot.Placeholder.TranslatePoint(new(0, 0), EventField);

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
                    Canvas.SetLeft(Segment, slotPoint.X);
                    Canvas.SetTop(Segment, slotPoint.Y);

                    if (targetedSlot != null) targetedSlot.InstalledSegment = Segment;

                    Segment.BeginAnimation(Canvas.LeftProperty, null);
                    Segment.BeginAnimation(Canvas.TopProperty, null);
                };

                Segment.IsHitTestVisible = false;
                Segment.Cursor = Cursors.Arrow;

                Segment.BeginAnimation(Canvas.LeftProperty, animationX);
                Segment.BeginAnimation(Canvas.TopProperty, animationY);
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
                    Canvas.SetLeft(Segment, slotPoint.X);
                    Canvas.SetTop(Segment, slotPoint.Y);

                    Segment.BeginAnimation(Canvas.LeftProperty, null);
                    Segment.BeginAnimation(Canvas.TopProperty, null);
                };

                Segment.IsHitTestVisible = true;

                Segment.BeginAnimation(Canvas.LeftProperty, animationX);
                Segment.BeginAnimation(Canvas.TopProperty, animationY);
            }

            var freeSlots = _slots.Where(slot => !slot.IsOccupied);
            if (freeSlots.FirstOrDefault() == null)
            {
                DoubleAnimation animation = new DoubleAnimation
                {
                    From = 0,
                    To = 1,
                    Duration = TimeSpan.FromMilliseconds(250),
                    BeginTime = TimeSpan.FromMilliseconds(300),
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

        private GarlandSegment CreateSegment(double x, double y)
        {
            GarlandSegment segment = new()
            {
                Mode = GarlandMode.Unlit,
                Width = 283,
                Height = 65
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
                BeginTime = TimeSpan.FromMilliseconds(1000),
            };
            animation.Completed += (s, e) =>
            {
                TurnOnBox.Visibility = Visibility.Collapsed;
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
