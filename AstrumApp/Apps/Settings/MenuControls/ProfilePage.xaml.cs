using AstrumApp.Apps.Settings.Navigation;
using AstrumApp.Services;
using AstrumApp.Session;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace AstrumApp.Apps.Settings
{
    public class DecorationCard : INotifyPropertyChanged
    {
        public ImageSource Avatar { 
            get => _avatar ?? _defaultAvatar;
            set 
            {
                _avatar = value;
            }
        }

        public ImageSource? AvatarDecoration => FrozenImage.CreateFromUri(AvatarDecorationPath);
        public string? AvatarDecorationPath => $"pack://application:,,,/Assets/AvatarDecorations/{AvatarDecorationID}.png";
        public bool IsActive
        {
            get => _isActive;
            set
            {
                if (_isActive == value) return;

                _isActive = value;
                OnPropertyChanged(nameof(IsActive));
            }
        }
        public string AvatarDecorationID { get; set; } = string.Empty;

        public event PropertyChangedEventHandler? PropertyChanged;

        private void OnPropertyChanged(string? name = null) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

        private bool _isActive = false;
        private ImageSource? _avatar;
        private ImageSource _defaultAvatar = FrozenImage.CreateFromUri(AppPaths.DefaultAvatarPath)!;
    }
    public partial class ProfilePage : UserControl
    {
        ObservableCollection<DecorationCard> Decorations = new();
        public ProfilePage()
        {
            InitializeComponent();

            UserCardControl.DataContext = App.Session.Profile;

            UserCardControl.Clicked += () =>
            {
                App.Navigation.NavigatePage(NavigationPage.ProfileEdit);
            };

            Loaded += LoadDecorationCards;
            App.Session.Profile.PropertyChanged += Profile_PropertyChanged;
        }

        private void Profile_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (string.IsNullOrEmpty(e.PropertyName) ||  e.PropertyName == nameof(App.Session.Profile.AvatarDecoration))
            {
                LoadDecorationCards(new(), new());
            }
        }

        private void LoadDecorationCards(object sender, RoutedEventArgs e)
        {
            Decorations.Clear();

            HashSet<string> unlocked = App.Session.Profile.AvatarDecorationsUnlocked;

            DecorationCard NoneCard = new()
            {
                Avatar = App.Session.Profile.Avatar,
                IsActive = string.IsNullOrEmpty(App.Session.Profile.AvatarDecorationPath) || App.Session.Profile.AvatarDecorationPath == "none"
            };
            Decorations.Add(NoneCard);

            foreach (string decoration in unlocked)
            {
                DecorationCard card = new()
                {
                    Avatar = App.Session.Profile.Avatar,
                    AvatarDecorationID = decoration,
                    IsActive = decoration == App.Session.Profile.AvatarDecorationPath
                };
                Decorations.Add(card);
            }

            DecorationBoxes.ItemsSource = Decorations;
        }

        private void ChangeActiveCard(DecorationCard selectedCard)
        {
            foreach (DecorationCard card in Decorations)
            {
                card.IsActive = card.AvatarDecorationID == selectedCard.AvatarDecorationID;
            }
        }

        private void Decoration_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.DataContext is DecorationCard card && !card.IsActive)
            {
                App.Session.Profile.AvatarDecorationPath = card.AvatarDecorationID;
                App.WinterUpdateCoordinator.EquipDecoration(card.AvatarDecorationID);
                ChangeActiveCard(card);
            }
        }
    }
}
