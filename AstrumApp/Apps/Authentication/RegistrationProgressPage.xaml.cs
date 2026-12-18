using AstrumApp.AuthManager;
using AstrumApp.Services;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace AstrumApp.Apps.Authentication
{
    public partial class RegistrationProgressPage : UserControl
    {
        public RegistrationProgressPage()
        {
            InitializeComponent();

            Loaded += async (s, e) =>
            {
                _ = SavingData();
            };
            ProgressPageControl.IsSuccessfulResult += isSuccessful =>
            {
                if (isSuccessful)
                {
                    MainAuthWindow.Instance.CloseAuth();
                }
                else
                {
                    App.Notifications.Show("Ошибка регистрации", CardTypes.Error);
                    MainAuthWindow.Instance.NavigateToPage(NavigationPage.Registration, Directions.Right);
                }
            };
        }

    public async Task SavingData()
        {
            ProgressPageControl.SetStatus("Создаём аккаунт...");
            AuthResult result = await App.Supabase.Registration();
            if (result.Success)
            {
                ProgressPageControl.SetStatus("Загружаем аватарку...");
                string newPath = await App.Supabase.FirstUploadAvatarAsync(AppPaths.AvatarPathTemp);
                ProgressPageControl.SetStatus("Сохраняем аватарку...");
                bool avatarSaved = await App.Supabase.UpdateAvatarPathAsync(newPath);

                if (avatarSaved)
                {
                    ProgressPageControl.ShowSuccess();
                    BitmapSource? file = FrozenImage.CreateFromUri(AppPaths.AvatarPathTemp);
                    FrozenImage.DeleteFile(AppPaths.AvatarPathTemp);
                    if (file != null)
                    {
                        FrozenImage.SaveToFile(file, AppPaths.AvatarPath);
                    }
                }
                else
                    ProgressPageControl.ShowError();
            }
            else
            {
                if (result.Error != null) ProgressPageControl.ShowError(result.Error);
                else ProgressPageControl.ShowError();
            }
        }
    }
}
