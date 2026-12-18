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
using System.Windows.Media.Animation;

namespace AstrumApp.Controls.Seasonal
{
    public enum AstriState
    {
        None,
        Dialogue,
        Gift
    }
    public partial class AstriControl : UserControl
    {
        public event EventHandler? EventAccepted;

        public event EventHandler? EventDeclined;

        public event EventHandler? RewardClaimRequested;
        public GiftOpeningControl? Gift { get; private set; }
        public AstriControl()
        {
            InitializeComponent();
        }

        public void Show(bool cancelButton = true)
        {
            DialogueCancelButton.Visibility = cancelButton ? Visibility.Visible : Visibility.Collapsed;

            AstriImage.BeginAnimation(OpacityProperty, null);
            AstriImage.Visibility = Visibility.Visible;
            AstriImage.Opacity = 1;

            AstriMain.BeginAnimation(OpacityProperty, null);

            AstriMain.Opacity = 0;
            AstriMain.Visibility = Visibility.Visible;

            var animation = new DoubleAnimation
            {
                From = 0,
                To = 1,
                Duration = TimeSpan.FromMilliseconds(400)
            };

            animation.Completed += (s, e) =>
            {
                AstriMain.BeginAnimation(OpacityProperty, null);
                AstriMain.Opacity = 1;
            };

            AstriMain.BeginAnimation(OpacityProperty, animation);
        }

        public DoubleAnimation Hide()
        {
            double opacity = AstriMain.Opacity;

            AstriMain.BeginAnimation(OpacityProperty, null);
            AstriMain.Opacity = opacity;

            var animation = new DoubleAnimation
            {
                From = opacity,
                To = 0,
                Duration = TimeSpan.FromMilliseconds(400)
            };

            animation.Completed += (s, e) =>
            {
                AstriMain.BeginAnimation(OpacityProperty, null);
                AstriMain.Opacity = 0;
                AstriMain.Visibility = Visibility.Collapsed;
            };

            AstriMain.BeginAnimation(OpacityProperty, animation);

            return animation;
        }

        public void SetDialogue(string text, string buttonText)
        {
            DialogueText.Text = text;
            DialogueButton.Content = buttonText;
        }

        public void CreateGift(GiftData data)
        {
            if (Gift != null)
            {
                Gift.MouseLeftButtonDown -= GiftOpeningControl_MouseDown;
                Gift.RewardClaimRequested -= OnRewardClaimRequested;
            }

            GiftHost.Content = null;

            Gift = new GiftOpeningControl
            {
                Mode = GiftMode.Delivery
            };

            Gift.SetGift(data);

            Gift.MouseLeftButtonDown += GiftOpeningControl_MouseDown;
            Gift.RewardClaimRequested += OnRewardClaimRequested;

            GiftHost.Content = Gift;
        }

        private void OnRewardClaimRequested(object? sender, EventArgs e)
        {
            RewardClaimRequested?.Invoke(sender, e);
        }

        public static readonly DependencyProperty StateProperty = DependencyProperty.Register(
                nameof(State),
                typeof(AstriState),
                typeof(AstriControl),
                new PropertyMetadata(AstriState.None, OnStateChanged));

        public AstriState State
        {
            get => (AstriState)GetValue(StateProperty);
            set => SetValue(StateProperty, value);
        }

        private static void OnStateChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is AstriControl control && e.NewValue is AstriState newState)
            {
                control.ChangeAstriImage(newState);
            }
        }

        private void ChangeAstriImage(AstriState state)
        {
            switch (state)
            {
                case AstriState.Gift:
                    AstriImage.Source = new BitmapImage(new Uri("pack://application:,,,/Assets/Winter/gift_giver_astri.png"));

                    GiftHost.Visibility = Visibility.Visible;
                    DialogueContainer.Visibility = Visibility.Collapsed;
                    break;

                case AstriState.Dialogue:
                    AstriImage.Source = new BitmapImage( new Uri("pack://application:,,,/Assets/Winter/astri_greeting.png"));

                    GiftHost.Visibility = Visibility.Collapsed;
                    DialogueContainer.Visibility = Visibility.Visible;
                    break;
            }
        }

        private void GiftOpeningControl_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (sender is not GiftOpeningControl gift || gift.Mode != GiftMode.Delivery)
                return;

            if (gift.Mode != GiftMode.Delivery)
                return;
            var animation = new DoubleAnimation
            {
                To = 0,
                Duration = TimeSpan.FromMilliseconds(400),
            };

            animation.Completed += (s, e) =>
            {
                AstriImage.BeginAnimation(OpacityProperty, null);
                AstriImage.Visibility = Visibility.Hidden;
                AstriImage.Opacity = 0;
            };

            AstriImage.BeginAnimation(OpacityProperty, animation);

            gift.Mode = GiftMode.Opening;
        }

        private void DenyEvent(object sender, RoutedEventArgs e)
        {
            EventDeclined?.Invoke(this, EventArgs.Empty);
        }

        private void AcceptEvent(object sender, RoutedEventArgs e)
        {
            EventAccepted?.Invoke(this, EventArgs.Empty);
        }
    }
}
