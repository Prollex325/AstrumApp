using AstrumApp.Services.Configuration;
using System;
using System.Collections.Generic;
using System.ComponentModel;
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
    public enum GiftMode
    {
        UnderTree,
        Delivery,
        Opening
    }
    public enum GiftType
    {
        None,
        WinterBlue,
        WinterRed,
        WinterGreen
    }
    public enum RewardType
    {
        None,
        AvatarDecoration,

        Message
    }

    public class GiftData
    {
        public Guid Id { get; set; }
        public GiftType Type { get; set; }
        public RewardType RewardType { get; set; }
        public string RewardId { get; set; } = string.Empty;
        public string RewardName { get; set; } = string.Empty;
        public string RewardDescription { get; set; } = string.Empty;
    }

    public partial class GiftOpeningControl : UserControl
    {
        public event EventHandler? RewardClaimRequested;
        private bool _isOpening;
        private bool _isRewardPresented;
        private GiftData _giftData = new GiftData();
        private GiftMode _previousMode;
        public GiftOpeningControl()
        {
            InitializeComponent();
            Loaded += (s, e) =>
            {
                if (DesignerProperties.GetIsInDesignMode(this))
                    return;
                if (!_isOpening)
                {
                    ApplyMode();
                }
                else if (_isRewardPresented || _giftData.RewardType != RewardType.Message)
                {
                    StartRewardFloatAnimation();
                }
            };

            Unloaded += (s, e) =>
            {
                StopIdleAnimation();
                StopDeliveryIdleAnimation();
                ((Storyboard)Resources["RewardFloatAnimation"]).Remove(this);
            };

            ApplyGiftStyle(GiftType.WinterBlue);
        }

        public GiftData GetData()
        {
            return _giftData;
        }

        public void StartIdleAnimation()
        {
            var animation = (Storyboard)Resources["IdleAnimation"];
            animation.Begin(this, true);
        }

        public void StopIdleAnimation()
        {
            var animation = (Storyboard)Resources["IdleAnimation"];
            animation.Remove(this);
        }

        public void FailedClaim()
        {
            ClaimRewardButton.Content = _giftData.RewardType == RewardType.Message ? "Спасибо!" : "Забрать";
            ClaimRewardButton.IsEnabled = true;
        }

        public async Task CompleteClaimAsync()
        {
            _isRewardPresented = false;

            HideGiftComposition();

            if (_giftData.RewardType == RewardType.Message)
            {
                await CompleteMessageAsync();
                return;
            }

            var transforms = (TransformGroup)RewardHost.RenderTransform;
            var scale = (ScaleTransform)transforms.Children[0];
            var translate = (TranslateTransform)transforms.Children[1];

            // Запоминаем положение награды во время парения
            double currentY = translate.Y;

            // Останавливаем парение
            var floatAnimation = (Storyboard)Resources["RewardFloatAnimation"];
            floatAnimation.Remove(this);

            // Сохраняем высоту без резкого скачка
            translate.BeginAnimation(
                TranslateTransform.YProperty,
                new DoubleAnimation(currentY, currentY,
                    TimeSpan.Zero));

            var duration = TimeSpan.FromMilliseconds(750);

            // Полёт влево
            DoubleAnimation move = new DoubleAnimation
            {
                From = translate.X,
                To = -1200,
                Duration = duration,

                EasingFunction = new CubicEase
                {
                    EasingMode = EasingMode.EaseIn
                }
            };

            // Уменьшение награды
            DoubleAnimation shrink = new DoubleAnimation
            {
                To = 0.25,
                Duration = duration,

                EasingFunction = new SineEase
                {
                    EasingMode = EasingMode.EaseInOut
                }
            };

            // Исчезновение ближе к концу полёта
            DoubleAnimation fade = new DoubleAnimation
            {
                To = 0,
                BeginTime = TimeSpan.FromMilliseconds(500),
                Duration = TimeSpan.FromMilliseconds(250)
            };

            var completion = new TaskCompletionSource<bool>();

            fade.Completed += (s, e) =>
            {
                completion.TrySetResult(true);
            };

            translate.BeginAnimation(TranslateTransform.XProperty, move);

            scale.BeginAnimation(ScaleTransform.ScaleXProperty, shrink);
            scale.BeginAnimation(ScaleTransform.ScaleYProperty, shrink);

            RewardHost.BeginAnimation(UIElement.OpacityProperty, fade);

            await completion.Task;
        }

        public static readonly DependencyProperty ModeProperty = DependencyProperty.Register(
                    nameof(Mode),
                    typeof(GiftMode),
                    typeof(GiftOpeningControl),
                    new PropertyMetadata(GiftMode.Opening, OnModeChanged));

        public GiftMode Mode
        {
            get => (GiftMode)GetValue(ModeProperty);
            set => SetValue(ModeProperty, value);
        }

        public void SetGift(GiftData gift)
        {
            _giftData = gift;
            ApplyGiftStyle(gift.Type);
        }

        public RewardType GetRewardType()
        {
            return _giftData?.RewardType ?? RewardType.None;
        }

        private static void OnModeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is GiftOpeningControl gift)
            {
                gift._previousMode = (GiftMode)e.OldValue;
                gift.ApplyMode();
            }
        }

        private void ApplyMode()
        {
            if (DeliveryScale == null)
                return;

            bool isDelivery = Mode == GiftMode.Delivery || Mode == GiftMode.UnderTree;

            if (isDelivery)
            {
                DeliveryScale.ScaleX = 0.55;
                DeliveryScale.ScaleY = 0.55;
            } else if (_previousMode == GiftMode.UnderTree)
            {
                DeliveryScale.ScaleX = 0.22;
                DeliveryScale.ScaleY = 0.22;
                TransferGift();
            }
            else
            {
                TransferGift(); 
            }


            GiftShadow.Visibility = isDelivery
                ? Visibility.Collapsed
                : Visibility.Visible;

            GiftRoot.IsHitTestVisible = true;

            if (!IsLoaded || DesignerProperties.GetIsInDesignMode(this))
                return;

            if (Mode == GiftMode.Delivery)
            {
                StopIdleAnimation();
                StartDeliveryIdleAnimation();
            }
            else if (!_isOpening)
            {
                PrepareReward();
                //StartIdleAnimation();
            }
        }

        private void ApplyGiftStyle(GiftType type)
        {
            switch (type)
            {
                case GiftType.WinterBlue:
                    SetGiftBrushes("WinterBlue", "WinterBlue");

                    SetGiftColors(
                        "#90ADDF",
                        "#A7BFE9",
                        "#163365",
                        "#BCD8FF",
                        "#FFE5AA",
                        "#AD793D",
                        "#EAC787",
                        "#400F2448");
                    break;

                case GiftType.WinterRed:
                    SetGiftBrushes("WinterRed", "WinterBlue");

                    SetGiftColors(
                        "#DA969E",
                        "#EDB0B5",
                        "#591B2B",
                        "#FFD0C7",
                        "#FFE5AA",
                        "#AD793D",
                        "#EAC787",
                        "#404A1725");
                    break;

                case GiftType.WinterGreen:
                    SetGiftBrushes("WinterGreen", "WinterGreen");

                    SetGiftColors(
                        "#91CBB0",
                        "#B3E1C9",
                        "#143D30",
                        "#C4F1DF",
                        "#F2F6FF",
                        "#71869E",
                        "#BBCBDF",
                        "#40123A30");
                    break;
            }
        }

        private void TransferGift()
        {
            if (App.Current.MainWindow is not MainWindow mainWindow)
                return;

            long delay = 650;
            var scaleAnimation = new DoubleAnimation
            {
                To = 1,
                Duration = TimeSpan.FromMilliseconds(delay),
                EasingFunction = new SineEase
                {
                    EasingMode = EasingMode.EaseInOut
                }
            };

            Point currentCenter = GiftRoot.TranslatePoint(
                new Point(
                    GiftRoot.ActualWidth / 2,
                    GiftRoot.ActualHeight / 2),
                mainWindow);

            double targetX = mainWindow.ActualWidth / 2 - currentCenter.X;
            double targetY = mainWindow.ActualHeight / 2 - currentCenter.Y;


            var translateXAnimation = new DoubleAnimation
            {
                To = targetX,
                Duration = TimeSpan.FromMilliseconds(delay),
                EasingFunction = new SineEase
                {
                    EasingMode = EasingMode.EaseInOut
                }
            };

            var translateYAnimation = new DoubleAnimationUsingKeyFrames
            {
                Duration = TimeSpan.FromMilliseconds(delay)
            };

            double startY = DeliveryTranslate.Y;

            translateYAnimation.KeyFrames.Add(
                new EasingDoubleKeyFrame(
                    startY,
                    KeyTime.FromPercent(0)));

            if (_previousMode == GiftMode.Delivery)
            {
                translateYAnimation.KeyFrames.Add(
                    new EasingDoubleKeyFrame(
                        (startY + targetY) / 2 - 50,
                        KeyTime.FromPercent(0.5),
                        new SineEase
                        {
                            EasingMode = EasingMode.EaseOut
                        }));
            }

            translateYAnimation.KeyFrames.Add(
                new EasingDoubleKeyFrame(
                    targetY,
                    KeyTime.FromPercent(1),
                    new SineEase
                    {
                        EasingMode = EasingMode.EaseInOut
                    }));

            translateXAnimation.Completed += (s, e) =>
            {
                StopDeliveryIdleAnimation();
                StartIdleAnimation();
            };


            DeliveryScale.BeginAnimation(ScaleTransform.ScaleXProperty, scaleAnimation);
            DeliveryScale.BeginAnimation(ScaleTransform.ScaleYProperty, scaleAnimation);

            DeliveryTranslate.BeginAnimation(TranslateTransform.XProperty, translateXAnimation);
            DeliveryTranslate.BeginAnimation(TranslateTransform.YProperty, translateYAnimation);
        }

        private void ClaimRewardButton_Click(object sender, RoutedEventArgs e)
        {
            if (!_isRewardPresented || !ClaimRewardButton.IsEnabled)
                return;

            ClaimRewardButton.IsEnabled = false;
            ClaimRewardButton.Content = _giftData.RewardType == RewardType.Message
                                         ? "До новых встреч!"
                                         : "Получаем…";

            RewardClaimRequested?.Invoke(this, EventArgs.Empty);
        }

        private void HideGiftComposition()
        {
            foreach (UIElement element in new UIElement[]
            {
                GiftBody,
                GiftInterior,
                GiftShadow,
                GiftGlow,
                RewardUi
            })
            {
                DoubleAnimation animation = new DoubleAnimation
                {
                    To = 0,
                    Duration = TimeSpan.FromMilliseconds(400),

                    EasingFunction = new SineEase
                    {
                        EasingMode = EasingMode.EaseInOut
                    }
                };

                element.BeginAnimation(UIElement.OpacityProperty, animation);
            }

            RewardUi.IsHitTestVisible = false;
        }

        private void PrepareReward()
        {
            RewardHost.Visibility = Visibility.Collapsed;
            MessageRewardHost.Visibility = Visibility.Collapsed;

            switch (_giftData.RewardType)
            {
                case RewardType.AvatarDecoration:

                    RewardHost.Visibility = Visibility.Visible;

                    RewardAvatarBrush.ImageSource =
                        App.Session.Profile.Avatar;

                    RewardDecoration.Source = new BitmapImage(
                        new Uri($"pack://application:,,,/Assets/AvatarDecorations/{_giftData.RewardId}.png"));

                    RewardNameText.Text = _giftData.RewardName;

                    break;

                case RewardType.Message:

                    MessageTitleText.Text = _giftData.RewardName;
                    MessageBodyText.Text = _giftData.RewardDescription;

                    break;
            }
        }

        private void GiftRoot_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (Mode == GiftMode.Delivery || Mode == GiftMode.UnderTree)
                return;
            if (_isOpening) return;
            StopDeliveryIdleAnimation();

            _isOpening = true;
            GiftRoot.Cursor = Cursors.Arrow;

            var transforms = (TransformGroup)GiftRoot.RenderTransform;
            var scale = (ScaleTransform)transforms.Children[0];
            var rotate = (RotateTransform)transforms.Children[1];

            // Запоминаем текущее положение подарка
            double scaleX = scale.ScaleX;
            double scaleY = scale.ScaleY;
            double angle = rotate.Angle;

            StopIdleAnimation();

            // Избегаем резкого скачка при смене анимаций
            scale.ScaleX = scaleX;
            scale.ScaleY = scaleY;
            rotate.Angle = angle;

            var animation = ((Storyboard)Resources["AnticipationAnimation"]).Clone();

            animation.Completed += (s, e) =>
            {
                var lidAnimation = (Storyboard)Resources["LidOpeningAnimation"];
                var burstAnimation = (Storyboard)Resources["MagicBurstAnimation"];

                lidAnimation.Begin(this, true);
                burstAnimation.Begin(this, true);

                SpawnParticles();

                switch (_giftData.RewardType)
                {
                    case RewardType.AvatarDecoration:

                        var rewardAnimation = ((Storyboard)Resources["RewardRevealAnimation"]).Clone();

                        rewardAnimation.Completed += (sender, args) => ShowRewardPresentation();

                        rewardAnimation.Begin(this, true);

                        break;

                    case RewardType.Message:

                        RevealMessage();

                        break;
                }
            };

            animation.Begin(this, true);
        }

        private void ShowRewardPresentation()
        {
            RewardUi.Visibility = Visibility.Visible;
            RewardUi.IsHitTestVisible = false;
            ClaimRewardButton.IsEnabled = false;

            bool isMessage = _giftData.RewardType == RewardType.Message;

            RewardHeaderText.Visibility = isMessage
                ? Visibility.Collapsed
                : Visibility.Visible;

            RewardNameText.Visibility = isMessage
                ? Visibility.Collapsed
                : Visibility.Visible;

            ClaimRewardButton.Content = isMessage
                ? "Спасибо!"
                : "Забрать";

            RewardTypeText.Visibility = isMessage
                ? Visibility.Collapsed
                : Visibility.Visible;

            var presentation = ((Storyboard)Resources["RewardPresentationAnimation"]).Clone();
            presentation.Completed += (s, e) =>
            {
                _isRewardPresented = true;
                RewardUi.IsHitTestVisible = true;
                ClaimRewardButton.IsEnabled = true;

                if (IsLoaded)
                    StartRewardFloatAnimation();
            };

            presentation.Begin(this, true);
        }

        private void StartRewardFloatAnimation()
        {
            var animation = (Storyboard)Resources["RewardFloatAnimation"];
            animation.Begin(this, true);
        }

        private void SpawnParticles()
        {
            const int particleCount = 18;

            for (int i = 0; i < particleCount; i++)
            {
                double size = Random.Shared.Next(5, 13);

                double angle = Random.Shared.Next(195, 346)
                               * Math.PI / 180;

                double distance = Random.Shared.Next(60, 140);

                double targetX = Math.Cos(angle) * distance;
                double targetY = Math.Sin(angle) * distance;

                var translate = new TranslateTransform();
                var rotate = new RotateTransform();

                var transforms = new TransformGroup();
                transforms.Children.Add(rotate);
                transforms.Children.Add(translate);

                var particle = new Path
                {
                    Data = (Geometry)Resources["GiftStarGeometry"],

                    Width = size,
                    Height = size,
                    Stretch = Stretch.Uniform,

                    Fill = i % 3 == 0
                        ? Brushes.LightSkyBlue
                        : new SolidColorBrush(Color.FromRgb(255, 227, 160)),

                    Opacity = 0,
                    RenderTransform = transforms,
                    RenderTransformOrigin = new Point(0.5, 0.5)
                };

                // Центр открытой коробки
                Canvas.SetLeft(particle, 110 - size / 2);
                Canvas.SetTop(particle, 80 - size / 2);

                ParticlesCanvas.Children.Add(particle);

                TimeSpan duration = TimeSpan.FromMilliseconds(
                    Random.Shared.Next(850, 1300));

                TimeSpan delay = TimeSpan.FromMilliseconds(
                    Random.Shared.Next(0, 150));

                // Горизонтальное движение
                DoubleAnimation moveX = new DoubleAnimation
                {
                    From = 0,
                    To = targetX,
                    Duration = duration,
                    BeginTime = delay,

                    EasingFunction = new CubicEase
                    {
                        EasingMode = EasingMode.EaseOut
                    }
                };

                // Вертикальное движение
                DoubleAnimationUsingKeyFrames moveY = new()
                {
                    Duration = duration,
                    BeginTime = delay
                };

                moveY.KeyFrames.Add(
                    new EasingDoubleKeyFrame(0,
                        KeyTime.FromPercent(0)));

                moveY.KeyFrames.Add(
                    new EasingDoubleKeyFrame(targetY,
                        KeyTime.FromPercent(0.65),
                        new CubicEase
                        {
                            EasingMode = EasingMode.EaseOut
                        }));

                moveY.KeyFrames.Add(
                    new EasingDoubleKeyFrame(targetY + 25,
                        KeyTime.FromPercent(1),
                        new SineEase
                        {
                            EasingMode = EasingMode.EaseIn
                        }));

                // Вращение звёздочки
                DoubleAnimation rotation = new DoubleAnimation
                {
                    From = 0,
                    To = Random.Shared.Next(-180, 181),
                    Duration = duration,
                    BeginTime = delay
                };

                // Появление и исчезновение
                DoubleAnimationUsingKeyFrames opacity = new()
                {
                    Duration = duration,
                    BeginTime = delay
                };

                opacity.KeyFrames.Add(
                    new EasingDoubleKeyFrame(0,
                        KeyTime.FromPercent(0)));

                opacity.KeyFrames.Add(
                    new EasingDoubleKeyFrame(1,
                        KeyTime.FromPercent(0.15)));

                opacity.KeyFrames.Add(
                    new EasingDoubleKeyFrame(1,
                        KeyTime.FromPercent(0.45)));

                opacity.KeyFrames.Add(
                    new EasingDoubleKeyFrame(0,
                        KeyTime.FromPercent(1)));

                // Удаляем частицу после завершения
                opacity.Completed += (s, e) =>
                {
                    ParticlesCanvas.Children.Remove(particle);
                };

                translate.BeginAnimation(TranslateTransform.XProperty, moveX);
                translate.BeginAnimation(TranslateTransform.YProperty, moveY);
                rotate.BeginAnimation(RotateTransform.AngleProperty, rotation);
                particle.BeginAnimation(UIElement.OpacityProperty, opacity);
            }
        }

        private void StartDeliveryIdleAnimation()
        {
            var transforms = (TransformGroup)GiftRoot.RenderTransform;
            var translate = (TranslateTransform)transforms.Children[2];

            DoubleAnimation animation = new DoubleAnimation
            {
                From = 0,
                To = -10,
                Duration = TimeSpan.FromMilliseconds(1400),
                AutoReverse = true,
                RepeatBehavior = RepeatBehavior.Forever,
                EasingFunction = new SineEase
                {
                    EasingMode = EasingMode.EaseInOut
                }
            };

            translate.BeginAnimation(TranslateTransform.YProperty, animation);
        }

        private void StopDeliveryIdleAnimation()
        {
            var transforms = (TransformGroup)GiftRoot.RenderTransform;
            var translate = (TranslateTransform)transforms.Children[2];

            double currentY = translate.Y;

            translate.BeginAnimation(TranslateTransform.YProperty, null);

            translate.Y = currentY;
        }

        private async Task CompleteMessageAsync()
        {
            var duration = TimeSpan.FromMilliseconds(600);

            // Небольшой подъём
            var move = new DoubleAnimation
            {
                To = -30,
                Duration = duration,
                EasingFunction = new SineEase
                {
                    EasingMode = EasingMode.EaseInOut
                }
            };

            // Плавное уменьшение
            var shrink = new DoubleAnimation
            {
                To = 0.85,
                Duration = duration,
                EasingFunction = new SineEase
                {
                    EasingMode = EasingMode.EaseInOut
                }
            };

            // Исчезновение открытки
            var fade = new DoubleAnimation
            {
                To = 0,
                Duration = duration,
                EasingFunction = new SineEase
                {
                    EasingMode = EasingMode.EaseIn
                }
            };

            var completion = new TaskCompletionSource<bool>();

            fade.Completed += (s, e) =>
            {
                MessageRewardHost.Visibility = Visibility.Collapsed;
                completion.TrySetResult(true);
            };

            MessageTranslate.BeginAnimation(
                TranslateTransform.YProperty, move);

            MessageScale.BeginAnimation(
                ScaleTransform.ScaleXProperty, shrink);

            MessageScale.BeginAnimation(
                ScaleTransform.ScaleYProperty, shrink);

            MessageRewardHost.BeginAnimation(
                UIElement.OpacityProperty, fade);

            await completion.Task;
        }

        private void RevealMessage()
        {
            MessageRewardHost.Visibility = Visibility.Visible;

            var animation = new DoubleAnimation
            {
                From = 0,
                To = 1,
                BeginTime = TimeSpan.FromMilliseconds(270),
                Duration = TimeSpan.FromMilliseconds(650),

                EasingFunction = new CubicEase
                {
                    EasingMode = EasingMode.EaseOut
                }
            };

            MessageScale.BeginAnimation(
                ScaleTransform.ScaleXProperty, animation);

            animation.Completed += (s, e) =>
            {
                ShowRewardPresentation();
            };

            MessageScale.BeginAnimation(
                ScaleTransform.ScaleYProperty, animation);
        }

        private void SetGiftBrushes(string bodyPrefix, string ribbonPrefix)
        {
            Resources["GiftBodyBrush"] =
                Resources[$"{bodyPrefix}GiftBodyBrush"];

            Resources["GiftLidBrush"] =
                Resources[$"{bodyPrefix}GiftLidBrush"];

            Resources["GiftInteriorBrush"] =
                Resources[$"{bodyPrefix}GiftInteriorBrush"];

            Resources["GiftGlowBrush"] =
                Resources[$"{bodyPrefix}GiftGlowBrush"];

            Resources["GiftRibbonBrush"] =
                Resources[$"{ribbonPrefix}GiftRibbonBrush"];

            Resources["GiftInteriorRimBrush"] =
                Resources[$"{bodyPrefix}GiftInteriorRimBrush"];

        }

        private void SetGiftColors(
                    string bodyStroke,
                    string lidStroke,
                    string bodyShade,
                    string star,
                    string bowStroke,
                    string bowFold,
                    string ribbonStroke,
                    string lidShadow)
        {
            SetColor("GiftBodyStrokeBrush", bodyStroke);
            SetColor("GiftLidStrokeBrush", lidStroke);
            SetColor("GiftBodyShadeBrush", bodyShade);
            SetColor("GiftStarBrush", star);
            SetColor("GiftBowStrokeBrush", bowStroke);
            SetColor("GiftBowFoldBrush", bowFold);
            SetColor("GiftRibbonStrokeBrush", ribbonStroke);
            SetColor("GiftLidShadowBrush", lidShadow);
        }

        private void SetColor(string key, string color)
        {
            Resources[key] = new SolidColorBrush(
                (Color)ColorConverter.ConvertFromString(color));
        }
    }
}
