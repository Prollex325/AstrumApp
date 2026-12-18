using AstrumApp.Services;
using System.Windows.Controls;

namespace AstrumApp.Apps.Authentication
{
    public partial class SetAvatarPage : UserControl
    {
        public SetAvatarPage()
        {
            InitializeComponent();

            string? localAvatar = AppPaths.AvatarPathTemp;

            AvatarPicker.AvatarSaved += image =>
            {
                if (image == null)
                {
                    if (MessageBox.Show("Вы не выбрали аватарку.\nХотите продолжить без неё?", "", MessageBoxButton.YesNo, MessageBoxType.Warning) == MessageBoxResult.No)
                    {
                        return;
                    } else
                    {
                        FrozenImage.DeleteFile(localAvatar);
                    }
                } else
                {
                    localAvatar = FrozenImage.SaveToFile(image, AppPaths.AvatarPathTemp);
                }
                MainAuthWindow.Instance?.NavigateToPage(NavigationPage.UserCard, Directions.Left);
            };

            AvatarPicker.EditCancelled += () =>
            {
                MainAuthWindow.Instance?.NavigateToPage(NavigationPage.UserCard, Directions.Left);
            };

            AvatarPicker.EditBack += () =>
            {
                MainAuthWindow.Instance?.NavigateToPage(NavigationPage.Bio, Directions.Right);
            };
        }
    }
}
