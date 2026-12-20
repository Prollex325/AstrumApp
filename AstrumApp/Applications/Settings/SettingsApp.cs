using AstrumApp.Core.Applications;
using System.Windows.Controls;


namespace AstrumApp.Applications.Settings
{
    internal class SettingsApp : IAppModule
    {
        public AppId Id { get; } = BuiltInAppIds.Settings;
        public string Name { get; } = "Настройки";
        public string Icon { get; } = "/Assets/icons/Navigator/settings.png";

        public UserControl CreateView(IAppContext context)
        {
            return new SettingsView(context);
        }
    }
}
