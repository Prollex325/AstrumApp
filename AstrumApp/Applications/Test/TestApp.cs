using AstrumApp.Core.Applications;
using AstrumApp.Shell;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Controls;

namespace AstrumApp.Applications.Test
{
    internal class TestApp : IAppModule
    {
        public AppId Id { get; } = BuiltInAppIds.Test;
        public string Name { get; } = "Тестовое приложение";
        public string Icon { get; } = "/Assets/icons/Navigator/games.png";

        public UserControl CreateView(IAppContext context)
        {
            return new TestUserControl(context);
        }
    }
}
