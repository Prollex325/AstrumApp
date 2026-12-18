using System.Windows;
using System.Windows.Controls;

namespace AstrumApp.Apps.Authentication
{

    public partial class SelectProfilePage : UserControl
    {   
        public SelectProfilePage()
        {
            InitializeComponent();
        }

        private void GetLocalAccounts(object sender, RoutedEventArgs e)
        {
            AccountsList.ItemsSource = App.AccountManager.LoadAllCacheProfiles(false);
        }

        private void SelectProfile(object sender, RoutedEventArgs e)
        {
            if (sender is Button button)
            {
                if (button.DataContext is AccountCard card)
                {
                    if (!card.IsActive)
                    {
                        _ = App.AccountManager.SelectAccount(card.ID);
                    }
                }
            }
        }

        private void ToRegisterPage(object sender, RoutedEventArgs e)
        {
            MainAuthWindow.Instance.NavigateToPage(NavigationPage.Registration, Directions.Left);
        }

        private void ToLoginPage(object sender, RoutedEventArgs e)
        {
            MainAuthWindow.Instance.NavigateToPage(NavigationPage.Login, Directions.Left);
        }

        private void ChangeRememberChoice(object sender, RoutedEventArgs e)
        {
            App.AccountManager.RememberChoice = RememberChoice.IsChecked ?? false;
        }
    }
}
