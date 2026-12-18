using ICSharpCode.AvalonEdit.Document;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Transactions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;

namespace AstrumApp.Controls.Seasonal
{
    public enum OrnamentType
    {
        None,
        Red,
        Blue,
        Gold,
        Star
    }
    internal class OrnamentData
    {
        public OrnamentType Type { get; set; }
        public double X { get; set; }
        public double Y { get; set; }

    }
    public partial class WinterTreeControl : UserControl
    {
        public bool isBig = false;
        public event EventHandler? RewardClaimRequested;

        private Point _startMouse;
        private Point _startCoords;
        private bool _drag;
        private OrnamentControl Ornament;
        private HashSet<OrnamentControl> _placedOrnaments = new();
        private int _activeAnimations = 0;
        private List<Point> _giftPoints = new()
        {
            new Point(-33, 146),
            new Point(77, 146),
            new Point(22, 157),
        };

        public WinterTreeControl() 
        {
            InitializeComponent();
        }

        public async Task StartEvent()
        {
            TreeCanvas.IsHitTestVisible = true;

            await AnimateTreeSize(true);

            GenerateOrnaments();

            OrnamentTray.Visibility = Visibility.Visible;
            CompleteTreeButton.Visibility = Visibility.Visible;

            var elements = TreeCanvas.Children
                .OfType<OrnamentControl>()
                .Cast<FrameworkElement>()
                .Append(OrnamentTray)
                .Append(CompleteTreeButton)
                .ToArray();

            foreach (var element in elements)
                element.Opacity = 0;

            await Task.WhenAll(elements.Select(element =>
                AnimateProperty(element, OpacityProperty, 1, 250)));

            TreeCanvas.IsHitTestVisible = true;
        }

        public async Task CompleteEvent()
        {
            TreeCanvas.IsHitTestVisible = true;

            await Task.WhenAll(
                AnimateProperty(OrnamentTray, OpacityProperty, 0, 250),
                AnimateProperty(CompleteTreeButton, OpacityProperty, 0, 250)
            );

            OrnamentTray.Visibility = Visibility.Collapsed;
            CompleteTreeButton.Visibility = Visibility.Collapsed;

            await AnimateTreeSize(false);

            App.WinterUpdateCoordinator.CompleteGameplay();
        }

        public async Task Show()
        {
            await LoadFromFile();
        }

        public void Hide()
        {
            foreach (var ornament in _placedOrnaments)
            {
                TreeCanvas.Children.Remove(ornament);
            }
            _placedOrnaments.Clear();
        }

        public void CreateGifts(List<GiftData> gifts)
        {
            foreach (GiftOpeningControl gift in GiftCanvas.Children.OfType<GiftOpeningControl>().ToList())
            {
                GiftCanvas.Children.Remove(gift);
            }

            int pointCounter = 0;
            foreach (var gift in gifts.Take(3))
            {
                var giftControl = new GiftOpeningControl
                {
                    Mode = GiftMode.UnderTree
                };

                giftControl.SetGift(gift);

                giftControl.Width = 136;
                giftControl.Height = 136;

                giftControl.MouseDown += TreeGift_MouseDown;
                giftControl.RewardClaimRequested += OnRewardClaimRequested;

                Canvas.SetLeft(giftControl, _giftPoints[pointCounter].X);
                Canvas.SetTop(giftControl, _giftPoints[pointCounter].Y);

                GiftCanvas.Children.Add(giftControl);

                pointCounter++;
            }
        }

        private void OnRewardClaimRequested(object? sender, EventArgs e)
        {
            RewardClaimRequested?.Invoke(sender, e);
        }

        private Task AnimateTreeSize(bool enlarged)
        {
            isBig = enlarged;

            double width = enlarged ? 288 : 180;
            double height = enlarged ? 400 : 250;

            return Task.WhenAll(
                AnimateProperty(TreeViewbox, WidthProperty, width, 500),
                AnimateProperty(TreeViewbox, HeightProperty, height, 500)
            );
        }

        private void Ornament_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (sender is not OrnamentControl) return;
            if (!isBig) return;

            _drag = true;
            _startMouse = e.GetPosition(TreeCanvas);
            CompleteTreeButton.IsEnabled = false;

            Ornament = (OrnamentControl)sender;

            Ornament.Cursor = Cursors.Hand;

            _startCoords = new Point
            {
                X = Canvas.GetLeft(Ornament),
                Y = Canvas.GetTop(Ornament)
            };

            Mouse.Capture((UIElement)sender);
        }
        private void Ornament_MouseMove(object sender, MouseEventArgs e)
        {
            if (!_drag) return;

            var pos = e.GetPosition(TreeCanvas);

            double deltaX = pos.X - _startMouse.X;
            double newX = _startCoords.X + deltaX;

            double deltaY = pos.Y - _startMouse.Y;
            double newY = _startCoords.Y + deltaY;

            Canvas.SetLeft(Ornament, newX);
            Canvas.SetTop(Ornament, newY);
        }
        private async void Ornament_MouseUp(object sender, MouseButtonEventArgs e)
        {
            if (sender is not OrnamentControl) return;
            if (!isBig) return;

            _drag = false;
            Mouse.Capture(null);

            Point attachmentPoint = new Point( 
                Canvas.GetLeft(Ornament) + Ornament.Width / 2,
                Canvas.GetTop(Ornament) + 2 
                );

            bool isValid = TreeArea.Data.FillContains(attachmentPoint);

            if (Ornament != null)
            {
                var currentOrnament = Ornament;
                var returnCoords = _startCoords;

                if (Ornament.OrnamentType != OrnamentType.Star)
                {
                    if (!isValid)
                    {
                        AnimateOrnament(returnCoords, currentOrnament);
                    } else
                    {
                        _placedOrnaments.Add(currentOrnament);
                    }
                }
                else
                {
                    Point targetPoint = new Point(76, 0);

                    Point currentPoint = new Point
                    (
                        Canvas.GetLeft(currentOrnament),
                        Canvas.GetTop(currentOrnament)
                    );

                    double distance = (targetPoint - currentPoint).Length;;

                    if (distance < 20)
                    {
                        AnimateOrnament(targetPoint, currentOrnament);

                        _placedOrnaments.Add(currentOrnament);
                    }
                    else
                    {
                        AnimateOrnament(returnCoords, currentOrnament);
                    }
                }
            }
            UpdateCompleteButton();
        }

        private void GenerateOrnaments()
        {
            OrnamentType[] types =
            {
                OrnamentType.Red,
                OrnamentType.Blue,
                OrnamentType.Gold
            };

            for (int row = 0; row < 3; row++)
            {
                for (int col = 0; col < 3; col++)
                {
                    double x = -111 + col * 31;
                    double y = 71 + row * 27;

                    var ornamentControl = new OrnamentControl
                    {
                        OrnamentType = types[(row + col) % types.Length]
                    };

                    Canvas.SetLeft(ornamentControl, x);
                    Canvas.SetTop(ornamentControl, y);

                    TreeCanvas.Children.Add(ornamentControl);
                }
            }

            var star = new OrnamentControl
            {
                OrnamentType = OrnamentType.Star
            };

            Canvas.SetLeft(star, -85);
            Canvas.SetTop(star, 158);

            TreeCanvas.Children.Add(star);
        }

        private void ClearOrnaments()
        {
            foreach (var ornament in _placedOrnaments)
            {
                TreeCanvas.Children.Remove(ornament);
            }
            _placedOrnaments.Clear();
        }

        private void AnimateOrnament(Point targetPoint, OrnamentControl currentOrnament)
        {
            _activeAnimations++;
            DoubleAnimation animationX = new DoubleAnimation
            {
                To = targetPoint.X,
                Duration = TimeSpan.FromMilliseconds(250),
                EasingFunction = new CubicEase
                {
                    EasingMode = EasingMode.EaseOut
                }
            };

            DoubleAnimation animationY = new DoubleAnimation
            {
                To = targetPoint.Y,
                Duration = TimeSpan.FromMilliseconds(250),
                EasingFunction = new CubicEase
                {
                    EasingMode = EasingMode.EaseOut
                }
            };

            animationY.Completed += (s, e) =>
            {
                Canvas.SetLeft(currentOrnament, targetPoint.X);
                Canvas.SetTop(currentOrnament, targetPoint.Y);

                currentOrnament.BeginAnimation(Canvas.LeftProperty, null);
                currentOrnament.BeginAnimation(Canvas.TopProperty, null);

                _activeAnimations--;
                UpdateCompleteButton();
            };

            currentOrnament.BeginAnimation(Canvas.LeftProperty, animationX);
            currentOrnament.BeginAnimation(Canvas.TopProperty, animationY);
        }

        private void UpdateCompleteButton()
        {
            CompleteTreeButton.IsEnabled =
                _placedOrnaments.Count == 10 &&
                _activeAnimations == 0 &&
                !_drag;
        }

        private async void CompleteTreeButton_Click(object sender, RoutedEventArgs e)
        {
            CompleteTreeButton.IsEnabled = false;
            var ornaments = _placedOrnaments.Select(ornament => new OrnamentData
            {
                Type = ornament.OrnamentType,
                X = Math.Round(Canvas.GetLeft(ornament), 2),
                Y = Math.Round(Canvas.GetTop(ornament), 2)
            }).ToList();

            try
            {
                await SaveToFile(ornaments);
            }
            finally
            {
                CompleteTreeButton.IsEnabled = true;
                _ = CompleteEvent();
            }
        }

        private async Task SaveToFile(List<OrnamentData> ornaments)
        {
            if (ornaments.Count == 0) return;

            string json = JsonSerializer.Serialize(ornaments,
                    new JsonSerializerOptions
                    {
                        WriteIndented = true
                    });

            if (!Directory.Exists(AppPaths.WinterFolder)) Directory.CreateDirectory(AppPaths.WinterFolder);

            string? path = App.WinterUpdateCoordinator.GetTreePath();
            if (path == null) return;

            await File.WriteAllTextAsync(path, json);
        }

        private async Task<bool> LoadFromFile()
        {
            if (!Directory.Exists(AppPaths.WinterFolder)) return false;

            string? path = App.WinterUpdateCoordinator.GetTreePath();

            if (path == null || !File.Exists(path)) return false;

            string json = await File.ReadAllTextAsync(path);
            var ornaments = JsonSerializer.Deserialize<List<OrnamentData>>(json);

            if (ornaments == null) return false;

            foreach (var ornament in ornaments)
            {
                OrnamentControl ornamentControl = new OrnamentControl()!;
                ornamentControl.Cursor = Cursors.Arrow;

                ornamentControl.OrnamentType = ornament.Type;

                Canvas.SetLeft(ornamentControl, ornament.X);
                Canvas.SetTop(ornamentControl, ornament.Y);

                TreeCanvas.Children.Add(ornamentControl);
                _placedOrnaments.Add(ornamentControl);
            }
            return true;
        }

        private Task AnimateProperty(FrameworkElement element, DependencyProperty property, double target, int duration)
        {
            var tcs = new TaskCompletionSource<bool>();

            var animation = new DoubleAnimation
            {
                From = (double)element.GetValue(property),
                To = target,
                Duration = TimeSpan.FromMilliseconds(duration),
                EasingFunction = new CubicEase
                {
                    EasingMode = EasingMode.EaseInOut
                }
            };

            animation.Completed += (s, e) =>
            {
                element.BeginAnimation(property, null);
                element.SetValue(property, target);

                tcs.TrySetResult(true);
            };

            element.BeginAnimation(property, animation);

            return tcs.Task;
        }

        private void TreeGift_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (sender is not GiftOpeningControl gift || gift.Mode != GiftMode.UnderTree)
                return;

            if (!App.WinterUpdateCoordinator.CanOpenGift) return;

            if (!GiftCanvas.Children.Contains(gift)) return;

            if (App.Current.MainWindow is MainWindow mainWindow)
            {
                App.WinterUpdateCoordinator.CanOpenGift = false;
                Point giftPosition = gift.TranslatePoint(new Point(gift.ActualWidth / 2, gift.ActualHeight / 2), mainWindow.Main);
                double width = gift.ActualWidth, height = gift.ActualHeight;

                GiftCanvas.Children.Remove(gift);
                mainWindow.Main.Children.Add(gift);
                gift.Width = 340;
                gift.Height = 340;

                mainWindow.Main.UpdateLayout();

                Point currentPosition = gift.TranslatePoint(new Point(gift.ActualWidth / 2, gift.ActualHeight / 2), mainWindow.Main);
                
                gift.RenderTransform = new TranslateTransform(giftPosition.X - currentPosition.X, giftPosition.Y - currentPosition.Y);

                gift.Mode = GiftMode.Opening;
            }
        }
    }
}
