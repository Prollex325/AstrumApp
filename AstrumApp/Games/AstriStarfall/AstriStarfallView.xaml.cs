using AstrumApp.Services;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace AstrumApp.Games.AstriStarfall
{
    public partial class AstriStarfallView : UserControl
    {
        private int count = 0;
        private int remaining = 30;
        private bool _isGame = false;
        private DispatcherTimer _spawnTimer = new();
        private DispatcherTimer _gameTimer = new();
        private int start = 4000;
        private int stop = 5000;
        private int _best = 0;
        public AstriStarfallView()
        {
            InitializeComponent();

            Loaded += (s, e) =>
            {
                _best = App.SettingsService.StarfallBestScore;
                BestScore.Text = $"{_best}";
            };

            Unloaded += (s, e) =>
            {
                _spawnTimer.Stop();
                _gameTimer.Stop();
            };

            _spawnTimer.Tick += (s, e) => { CreateStar(); };
            _spawnTimer.Interval = TimeSpan.FromMilliseconds(400);

            _gameTimer.Tick += GameTimer;
            _gameTimer.Interval = TimeSpan.FromSeconds(1);
        }

        public void Open()
        {
            _best = App.SettingsService.StarfallBestScore;
            BestScore.Text = $"{_best}";
            StartScreen.Opacity = 1;
            StartScreen.Visibility = Visibility.Visible;
        }

        public void Close()
        {
            _spawnTimer.Stop();
            _gameTimer.Stop();
            ResetGame();
            if (App.Current.MainWindow is MainWindow window) window.CloseStarfall();
        }

        private void StartGame()
        {
            ResetGame();

            for (int i = 0; i < 10; i++)
            {
                CreateStar();
            }

            _isGame = true;

            _spawnTimer.Start();
            _gameTimer.Start();
        }

        private void EndGame()
        {
            FinalScore.Text = $"{count}";
            FinalScoreString.Text = StringFormatService.Format(count, "очко", "очка", "очков");

            NewRecordText.Visibility = _best < count ? Visibility.Visible : Visibility.Collapsed;

            if (_best < count)
            {
                _best = count;
                _ = App.SettingsService.SetStarfallBestScore(_best);
            }

            FinalBestScore.Text = $"{_best}";

            AnimateResultScreen(true);
        }

        private void BorderClicked(object sender, MouseButtonEventArgs e)
        {
            if (!_isGame) return;

            if (sender is Border star && star.Tag is int points)
            {
                Point coords = new(Canvas.GetLeft(star), Canvas.GetTop(star));

                GameCanvas.Children.Remove(star);

                string chr = points > 0 ? "+" : "";
                Brush brush = Brushes.White;

                if (star.Child is Canvas canvas)
                {
                    var starPath = canvas.Children
                        .OfType<Path>()
                        .FirstOrDefault(p => p.Name == "Star");

                    brush = starPath?.Fill ?? Brushes.White;
                }


                TextBlock text = new TextBlock
                {
                    FontFamily = new FontFamily("Segoe UI"),
                    Foreground = brush,
                    IsHitTestVisible = false,

                    Effect = new DropShadowEffect
                    {
                        Color = ((SolidColorBrush)brush).Color,
                        BlurRadius = 12,
                        ShadowDepth = 0,
                        Opacity = 0.45
                    }
                };

                text.Inlines.Add(new Run($"{chr}{points}")
                {
                    FontSize = 24,
                    FontWeight = FontWeights.Bold
                });

                text.Inlines.Add(new Run(
                    $" {StringFormatService.Format(Math.Abs(points), "очко", "очка", "очков")}")
                {
                    FontSize = 13,
                    FontWeight = FontWeights.Medium,
                    Foreground = brush
                });

                Canvas.SetLeft(text, coords.X);
                Canvas.SetTop(text, coords.Y);

                GameCanvas.Children.Add(text);

                AnimateText(text);

                count = Math.Max(0, count + points);
                Counter.Text = $"Счёт: {count}";
            }
        }

        private void CreateStar()
        {
            Border border = new Border
            {
                Background = Brushes.Transparent,
                Width = 30,
                Height = 30
            };

            int delay = Random.Shared.Next(start, stop);
            int random = Random.Shared.Next(100);
            Brush brush;

            if (random < 10)
            {
                border.Tag = 25;
                brush = (Brush)new BrushConverter().ConvertFromString("#70CFFF")!;
                delay = Random.Shared.Next(1000, 1600);
            }
            else if (random < 30)
            {
                border.Tag = -20;
                brush = (Brush)new BrushConverter().ConvertFromString("#EF6464")!;
            }
            else
            {
                border.Tag = 10;
                brush = (Brush)new BrushConverter().ConvertFromString("#FFD47C")!;
            }

            Canvas starCanvas = new Canvas
            {
                Width = 30,
                Height = 30,
                ClipToBounds = false,
                IsHitTestVisible = false
            };

            Color color = ((SolidColorBrush)brush).Color;

            // Хвост звезды
            var trail = new Path
            {
                Data = Geometry.Parse("M 15,0 L 25,60 L 5,60 Z"),

                Fill = new LinearGradientBrush(
                    Color.FromArgb(0, color.R, color.G, color.B),
                    Color.FromArgb(150, color.R, color.G, color.B),
                    90
                )
            };

            Canvas.SetTop(trail, -45);

            // Сама звезда
            var star = new Path
            {
                Name = "Star",

                Width = 30,
                Height = 30,
                Data = Geometry.Parse(
                    "M 50,0 L 65,35 L 100,38 L 74,63 " +
                    "L 82,100 L 50,80 L 18,100 L 26,63 " +
                    "L 0,38 L 35,35 Z"
                ),
                Fill = brush,
                Stretch = Stretch.Fill
            };

            starCanvas.Children.Add(trail);
            starCanvas.Children.Add(star);

            border.Child = starCanvas;

            border.MouseLeftButtonDown += BorderClicked;

            Canvas.SetLeft(border, Random.Shared.Next(0, (int)(GameCanvas.ActualWidth - border.Width)));

            GameCanvas.Children.Add(border);

            Animate(border, delay);
        }

        private void Animate(Border border, int delay)
        {
            DoubleAnimation animation = new DoubleAnimation
            {
                From = -30,
                To = GameCanvas.ActualHeight,
                Duration = TimeSpan.FromMilliseconds(delay)
            };

            animation.Completed += (s, e) =>
            {
                GameCanvas.Children.Remove(border);
            };

            border.BeginAnimation(Canvas.TopProperty, animation);
        }

        private void AnimateText(TextBlock text)
        {
            DoubleAnimation animationTop = new DoubleAnimation
            {
                To = Canvas.GetTop(text) - 30,
                Duration = TimeSpan.FromMilliseconds(300)
            };

            DoubleAnimation animationOpacity = new DoubleAnimation
            {
                To = 0,
                Duration = TimeSpan.FromMilliseconds(300)
            };

            animationOpacity.Completed += (s, e) =>
            {
                GameCanvas.Children.Remove(text);
            };

            text.BeginAnimation(Canvas.TopProperty, animationTop);
            text.BeginAnimation(OpacityProperty, animationOpacity);
        }

        private void GameTimer(object? sender, EventArgs e)
        {
            remaining--;

            Timer.Text = $"Осталось: {remaining} {StringFormatService.Format(remaining, "секунда", "секунды", "секунд")}";

            if (remaining <= 0)
            {
                _gameTimer.Stop();
                _spawnTimer.Stop();
                _isGame = false;
                EndGame();
                return;
            }

            if (remaining == 10)
            {
                start = 2000;
                stop = 3000;
                _spawnTimer.Interval = TimeSpan.FromMilliseconds(180);
            }
            else if (remaining == 20)
            {
                start = 3000;
                stop = 4000;
                _spawnTimer.Interval = TimeSpan.FromMilliseconds(300);
            }
        }

        private void ResetGame()
        {
            count = 0;
            remaining = 30;
            start = 4000;
            stop = 5000;
            _spawnTimer.Interval = TimeSpan.FromMilliseconds(400);
            Counter.Text = $"Счёт: {count}";
            Timer.Text = $"Осталось: {remaining} {StringFormatService.Format(remaining, "секунда", "секунды", "секунд")}";
            BestScore.Text = $"{_best}";
            GameCanvas.Children.Clear();
        }

        private void StartButton_Click(object sender, RoutedEventArgs e)
        {
            DoubleAnimation opacityAnimation = new()
            {
                To = 0,
                Duration = TimeSpan.FromMilliseconds(250)
            };

            opacityAnimation.Completed += (s, e) =>
            {
                StartScreen.Visibility = Visibility.Collapsed;
                StartScreen.BeginAnimation(OpacityProperty, null);

                StartGame();
            };

            StartScreen.BeginAnimation(OpacityProperty, opacityAnimation);
        }

        private void RestartButton_Click(object sender, RoutedEventArgs e)
        {
            StartGame();
            AnimateResultScreen(false);
        }

        private void CloseStarfall_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void CloseResultScreen_Click(object sender, RoutedEventArgs e)
        {
            GameCanvas.Children.Clear();
            StartScreen.Visibility = Visibility.Visible;
            DoubleAnimation opacityAnimation = new()
            {
                To = 1,
                Duration = TimeSpan.FromMilliseconds(250)
            };

            opacityAnimation.Completed += (s, e) =>
            {
                StartScreen.BeginAnimation(OpacityProperty, null);
            };

            AnimateResultScreen(false);
        }

        private void AnimateResultScreen(bool show)
        {
            if (show)
            {
                if (ResultScreen.Visibility != Visibility.Visible)
                    ResultScreen.Opacity = 0;

                ResultScreen.Visibility = Visibility.Visible;
            }

            DoubleAnimation opacityAnimation = new()
            {
                To = show ? 1 : 0,
                Duration = TimeSpan.FromMilliseconds(250)
            };

            DoubleAnimation scaleAnimation = new()
            {
                To = show ? 1 : 0.92,
                Duration = TimeSpan.FromMilliseconds(300),
                EasingFunction = new CubicEase
                {
                    EasingMode = show
                        ? EasingMode.EaseOut
                        : EasingMode.EaseIn
                }
            };

            if (!show)
            {
                scaleAnimation.Completed += (s, e) =>
                {
                    ResultScreen.Visibility = Visibility.Collapsed;
                };
            }

            var scale = (ScaleTransform)ResultCard.RenderTransform;

            ResultScreen.BeginAnimation(OpacityProperty, opacityAnimation);

            scale.BeginAnimation(ScaleTransform.ScaleXProperty, scaleAnimation);
            scale.BeginAnimation(ScaleTransform.ScaleYProperty, scaleAnimation);
        }
    }
}
