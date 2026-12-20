using AstrumApp.Core.Applications;
using AstrumApp.Shell;
using System.Windows.Controls;

namespace AstrumApp.Applications.TETST
{
    internal class SettingsAppTEST : IAppModule
    {
        public AppId Id { get; } = new AppId("ewwqe");
        public string Name { get; } = "Настройки";
        public string Icon { get; } = "/Assets/icons/Navigator/games.png";

        public UserControl CreateView(IAppContext context)
        {
            return new SettingsViewTEST(context);
        }
    }
}
