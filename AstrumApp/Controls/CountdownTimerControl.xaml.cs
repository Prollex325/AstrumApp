using AstrumApp.Models;
using System;
using System.Collections.Generic;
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

namespace AstrumApp.Controls
{
    public partial class CountdownTimerControl : UserControl
    {
        public event Action CountdownCompleted;
        public event Action HideCoundown;
        private DateTimeOffset targetDate;
        private DispatcherTimer _countdown = new();
 
        public CountdownTimerControl()
        {
            InitializeComponent();

            _countdown.Tick += (_, _) => UpdateCountdown();
            _countdown.Interval = TimeSpan.FromSeconds(1);

            Unloaded += (s, e) =>
            {
                StopCountDown();
            };
        }

        public void StartCountdown(CountdownInfo countdown)
        {
            TitleText.Text = countdown.Title;
            targetDate = countdown.TargetDate;
            AnimateAppearance();
            if (targetDate > DateTimeOffset.Now)
            {
                _countdown.Start();
            } else
            {
                HideCoundown?.Invoke();
            }
        }

        public void StopCountDown()
        {
            _countdown.Stop();
        }

        private void UpdateCountdown()
        {
            TimeSpan remaining = targetDate - DateTimeOffset.Now;

            if (remaining <= TimeSpan.Zero)
            {
                DaysText.Text = "00";
                HoursText.Text = "00";
                MinutesText.Text = "00";
                SecondsText.Text = "00";

                _countdown.Stop();

                CountdownCompleted?.Invoke();
                HideCoundown?.Invoke();
                return;
            }

            DaysText.Text = remaining.Days.ToString("D2");
            HoursText.Text = remaining.Hours.ToString("D2");
            MinutesText.Text = remaining.Minutes.ToString("D2");
            SecondsText.Text = remaining.Seconds.ToString("D2");
        }

        private void AnimateAppearance()
        {
            Visibility = Visibility.Visible;

            DoubleAnimation animation = new DoubleAnimation
            {
                From = 0,
                To = 1,
                Duration = TimeSpan.FromMilliseconds(400),
                EasingFunction = new CubicEase
                {
                    EasingMode = EasingMode.EaseOut
                }
            };

            BeginAnimation(OpacityProperty, animation);
        }
    }
}
