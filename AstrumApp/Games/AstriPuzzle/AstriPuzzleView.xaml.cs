using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.InteropServices;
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

namespace AstrumApp.Games.AstriPuzzle
{
    public partial class AstriPuzzleView : UserControl
    {
        private Border? _selectedItem;
        private bool _isSwapping = false;
        private bool _isCompleted = true;
        private List<int> _targetSequence = new List<int>();
        private int _permutations = 0;
        private int _slotsCount = 4;

        public AstriPuzzleView()
        {
            InitializeComponent();

            Loaded += (s, e) =>
            {
                NormalDifficulty.Checked += ChangeDifficulty_Click;
                HardDifficulty.Checked += ChangeDifficulty_Click;
                ImpossibleDifficulty.Checked += ChangeDifficulty_Click;
            };

            Unloaded += (s, e) =>
            {
                NormalDifficulty.Checked -= ChangeDifficulty_Click;
                HardDifficulty.Checked -= ChangeDifficulty_Click;
                ImpossibleDifficulty.Checked -= ChangeDifficulty_Click;
            };
        }

        public void Start()
        {
            CreateItems();
            StartGame(true);
        }

        private void StartGame(bool onStartUp = false)
        {
            HardDifficulty.Visibility = App.SettingsService.CompletedLevels < 1 ? Visibility.Collapsed : Visibility.Visible;
            ImpossibleDifficulty.Visibility = App.SettingsService.CompletedLevels < 2 ? Visibility.Collapsed : Visibility.Visible;

            AnimateStartButton(false);
            _selectedItem = null;
            _permutations = 0;

            ChangeDifficultyState(true);

            CorrectPositionsText.Text = $"Правильных позиций: 0 из {_targetSequence.Count}";
            MovesText.Text = $"Перестановок: {_permutations}";

            Result.Text = "РЕЗУЛЬТАТ";
            Hint.Text = "Нажми на два предмета, чтобы поменять их местами";

            Random.Shared.Shuffle(CollectionsMarshal.AsSpan(_targetSequence));

            int[] currentSequence;

            do
            {
                currentSequence = GenerateSequence();
            }
            while (CountMatches(currentSequence) != 0);

            ShuffleItems(currentSequence, onStartUp);

            foreach (Border item in ItemSlots.Children)
            {
                SolidColorBrush brush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#23374B"));

                item.Background = brush;
            }

            _isCompleted = false;
        }

        private int[] GenerateSequence()
        {
            int[] positions = new int[_slotsCount];

            for (int i = 0; i < _slotsCount; i++)
            {
                positions[i] = i;
            }

            Random.Shared.Shuffle(positions);

            return positions;
        }

        private int CountMatches(int[] currentSequence)
        {
            int count = 0;
            for (int i = 0; i < currentSequence.Length; i++)
            {
                if (currentSequence[i] == _targetSequence[i]) count++;
            }

            return count;
        }

        private void ShuffleItems(int[] positions, bool onStartUp)
        {
            foreach (Border item in ItemsCanvas.Children)
            {
                int index = Convert.ToInt32(item.Tag);

                double oldPos = Canvas.GetLeft(item);
                double newPos = Array.IndexOf(positions, index) * 110;

                DoubleAnimation firstAnimation = new DoubleAnimation
                {
                    From = oldPos,
                    To = newPos,
                    Duration = TimeSpan.FromMilliseconds(350),
                    EasingFunction = new CubicEase
                    {
                        EasingMode = EasingMode.EaseInOut
                    },
                    FillBehavior = FillBehavior.Stop
                };

                Canvas.SetLeft(item, newPos);

                if (!onStartUp) item.BeginAnimation(Canvas.LeftProperty, firstAnimation);
            }
        }

        private int CheckSequence()
        {
            int[] PlayerSequence = ItemsCanvas.Children
                .OfType<Border>()
                .OrderBy(item => Canvas.GetLeft(item))
                .Select(item => Convert.ToInt32(item.Tag))
                .ToArray();

            int count = CountMatches(PlayerSequence);

            CorrectPositionsText.Text = $"Правильных позиций: {count} из {_targetSequence.Count}";
            MovesText.Text = $"Перестановок: {_permutations}";

            if (_targetSequence.Count == count)
            {
                CompleteGame();
            }

            return count;
        }

        private void CreateItems()
        {
            string[] images =
            {
                "game_gift",
                "game_snowflake",
                "game_star",
                "game_tree",
                "game_snowman",
                "game_bell",
                "game_candy",
                "game_winterball",
            };

            int count = _slotsCount;
            GameField.Width = count * 110 - 10;
            ItemsCanvas.Width = GameField.Width;

            ItemSlots.Children.Clear();
            ItemsCanvas.Children.Clear();
            _targetSequence.Clear();

            for (int i = 0; i < count; i++)
            {
                Border slot = new Border
                {
                    Margin = new Thickness(0, 0, i == count - 1 ? 0 : 10, 0)
                };

                ItemSlots.Children.Add(slot);

                Border item = new Border
                {
                    Tag = i,
                    Background = new ImageBrush
                    {
                        ImageSource = new BitmapImage(new Uri($"pack://application:,,,/Assets/Winter/{images[i]}.png")),
                        Stretch = Stretch.Uniform
                    }
                };

                item.MouseLeftButtonUp += ItemClicked;

                Canvas.SetLeft(item, i * 110);
                Canvas.SetTop(item, 0);

                ItemsCanvas.Children.Add(item);

                _targetSequence.Add(i);
            }
        }

        private async void CompleteGame()
        {
            if (_slotsCount == 4 && App.SettingsService.CompletedLevels < 1)
            {
                _ = App.SettingsService.SetCompletedLevels(1);
            } else if (_slotsCount == 6 && App.SettingsService.CompletedLevels < 2)
            {
                _ = App.SettingsService.SetCompletedLevels(2);
            } else if (_slotsCount == 8 && App.SettingsService.CompletedLevels < 3)
            {
                _ = App.SettingsService.SetCompletedLevels(3);
            }

            var items = ItemsCanvas.Children
                .OfType<Border>()
                .OrderBy(item => Canvas.GetLeft(item))
                .ToArray();

            for (int i = 0; i < items.Length; i++)
            {
                AnimateColor((Border)ItemSlots.Children[i]);
                AnimateScale(items[i], 1.06);

                await Task.Delay(150);

                AnimateScale(items[i], 1);

                await Task.Delay(150);
            }

            AnimateStartButton(true);

            Result.Text = "ЗАГАДКА РАЗГАДАНА";
            Hint.Text = "Все предметы на своих местах!";

            _isCompleted = true;
        }

        private void SwapItems(Border first, Border second)
        {
            double firstPos = Canvas.GetLeft(first);
            double secondPos = Canvas.GetLeft(second);

            DoubleAnimation firstAnimation = new DoubleAnimation
            {
                From = firstPos,
                To = secondPos,
                Duration = TimeSpan.FromMilliseconds(350),
                EasingFunction = new CubicEase
                {
                    EasingMode = EasingMode.EaseInOut
                },
                FillBehavior = FillBehavior.Stop
            };

            DoubleAnimation secondAnimation = new DoubleAnimation
            {
                From = secondPos,
                To = firstPos,
                Duration = TimeSpan.FromMilliseconds(350),
                EasingFunction = new CubicEase
                {
                    EasingMode = EasingMode.EaseInOut
                },
                FillBehavior = FillBehavior.Stop
            };

            secondAnimation.Completed += (s, e) =>
            {
                _isSwapping = false;
                CheckSequence();
            };

            Canvas.SetLeft(first, secondPos);
            Canvas.SetLeft(second, firstPos);

            first.BeginAnimation(Canvas.LeftProperty, firstAnimation);
            second.BeginAnimation(Canvas.LeftProperty, secondAnimation);
        }

        private void AnimateStartButton(bool show)
        {
            if (!show && StartButton.Visibility == Visibility.Collapsed)
                return;

            double fromHeight = show ? 0 : StartButton.Height;
            double toHeight = show ? 42 : 0;

            double fromOpacity = show ? 0 : 1;
            double toOpacity = show ? 1 : 0;

            Thickness fromMargin = new Thickness(0, show ? 0 : 24, 0, 0);
            Thickness toMargin = new Thickness(0, show ? 24 : 0, 0, 0);

            var duration = TimeSpan.FromMilliseconds(300);

            var easing = new CubicEase
            {
                EasingMode = EasingMode.EaseOut
            };

            DoubleAnimation heightAnimation = new DoubleAnimation
            {
                From = fromHeight,
                To = toHeight,
                Duration = duration,
                EasingFunction = easing,
                FillBehavior = FillBehavior.Stop
            };

            DoubleAnimation opacityAnimation = new DoubleAnimation
            {
                From = fromOpacity,
                To = toOpacity,
                Duration = duration,
                EasingFunction = easing,
                FillBehavior = FillBehavior.Stop
            };

            ThicknessAnimation marginAnimation = new ThicknessAnimation
            {
                From = fromMargin,
                To = toMargin,
                Duration = duration,
                EasingFunction = easing,
                FillBehavior = FillBehavior.Stop
            };

            StartButton.Height = toHeight;
            StartButton.Opacity = toOpacity;
            StartButton.Margin = toMargin;

            StartButton.Visibility = Visibility.Visible;
            StartButton.IsHitTestVisible = false;

            opacityAnimation.Completed += (s, e) =>
            {
                if (!show)
                    StartButton.Visibility = Visibility.Collapsed;

                StartButton.IsHitTestVisible = show;
            };

            StartButton.BeginAnimation(HeightProperty, heightAnimation);
            StartButton.BeginAnimation(OpacityProperty, opacityAnimation);
            StartButton.BeginAnimation(MarginProperty, marginAnimation);
        }

        private void AnimateColor(Border item)
        {
            if (item.Background is not SolidColorBrush current)
                return;

            SolidColorBrush brush = new SolidColorBrush(current.Color);

            item.Background = brush;

            ColorAnimation animation = new ColorAnimation
            {
                To = Color.FromRgb(40, 99, 71),
                Duration = TimeSpan.FromMilliseconds(400),
                EasingFunction = new CubicEase
                {
                    EasingMode = EasingMode.EaseInOut
                }
            };

            brush.BeginAnimation(SolidColorBrush.ColorProperty, animation);
        }

        private void AnimateScale(Border item, double targetScale)
        {
            ScaleTransform scale;

            if (item.RenderTransform is ScaleTransform current)
                scale = current.CloneCurrentValue();
            else
                scale = new ScaleTransform(1, 1);

            item.RenderTransform = scale;

            DoubleAnimation animation = new DoubleAnimation
            {
                To = targetScale,
                Duration = TimeSpan.FromMilliseconds(150),
                EasingFunction = new CubicEase
                {
                    EasingMode = EasingMode.EaseOut
                }
            };

            scale.BeginAnimation(ScaleTransform.ScaleXProperty, animation);
            scale.BeginAnimation(ScaleTransform.ScaleYProperty, animation);
        }

        private void ItemClicked(object sender, MouseButtonEventArgs e)
        {
            if (_isSwapping || _isCompleted) return;

            if (sender is Border item)
            {
                if (_selectedItem == null)
                {
                    _selectedItem = item;
                    AnimateScale(_selectedItem, 1.06);
                }
                else if (_selectedItem == item)
                {
                    AnimateScale(_selectedItem, 1);
                    _selectedItem = null;
                }
                else
                {
                    ChangeDifficultyState(false);
                    _isSwapping = true;

                    AnimateScale(_selectedItem, 1);

                    _permutations++;

                    SwapItems(_selectedItem, item);

                    _selectedItem = null;
                }
            }
        }

        private void StartGame_Click(object sender, RoutedEventArgs e)
        {
            StartGame();
        }

        private void ChangeDifficultyState(bool state)
        {
            NormalDifficulty.IsEnabled = state;
            HardDifficulty.IsEnabled = state;
            ImpossibleDifficulty.IsEnabled = state;
        }

        private void ChangeDifficulty_Click(object sender, RoutedEventArgs e)
        {
            if (sender is RadioButton radio)
            {
                int newCount = Convert.ToInt32(radio.Tag);
                if (newCount != _slotsCount)
                {
                    _slotsCount = newCount;
                    CreateItems();
                    StartGame();
                }
            }
        }

        private void ClosePuzzle_Click(object sender, RoutedEventArgs e)
        {
            if (App.Current.MainWindow is MainWindow window)
                window.ClosePuzzle();
        }
    }
}
