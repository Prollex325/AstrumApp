using AstrumApp.Shell;
using AstrumApp.Shell.Navigation;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows.Controls;

namespace AstrumApp.Core.Applications
{
    internal class AppManager
    {
        private readonly ShellNavigator _shellNavigator;
        private readonly Dictionary<AppId, Func<IAppContext, UserControl>> _registeredApps = new()
        {
            [BuiltInAppIds.Test] = context => new TestUserControl(context),
            [BuiltInAppIds.Settings] = context => new SettingsTestApp(context)
        };

        private readonly Dictionary<AppId, UserControl> _runningApps = new();
        private AppId? _activeAppId;

        public AppManager(ShellNavigator navigator)
        {
            _shellNavigator = navigator;
        }

        public void Open(AppId app)
        {
            if (_runningApps.TryGetValue(app, out var runningApp))
            {
                _shellNavigator.NavigateTo(runningApp);
                _activeAppId = app;
            } else if (_registeredApps.TryGetValue(app, out var factory))
            {
                IAppContext context = new AppContext(this, app);
                UserControl view = factory(context);

                _runningApps.Add(app, view);

                _shellNavigator.NavigateTo(view);
                _activeAppId = app;
            }
        }

        public void Close(AppId app)
        {
            if (_runningApps.Remove(app) && _activeAppId == app)
                GoHome();
        }

        public void GoHome()
        {
            _shellNavigator.GoHome();
            _activeAppId = null;
        }
    }
}
