using System;
using System.Collections.Generic;
using System.Text;

namespace AstrumApp.SettingsManager
{
    public class AppSettings
    {
        public bool SnowEnabled { get; set; } = true;
        public bool GarlandEnabled { get; set; } = true;
        public bool MusicEnabled { get; set; } = true;
        public int CompletedLevels { get; set; } = 0;
        public int StartfallBestScore { get; set; } = 0;
        public double MusicVolume { get; set; } = 0.2;
        public int OnboardingVersion { get; set; } = 0;
    }
}
