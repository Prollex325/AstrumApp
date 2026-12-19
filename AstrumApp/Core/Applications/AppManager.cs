using AstrumApp.Shell;
using AstrumApp.Shell.Navigation;
using Supabase.Gotrue;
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

        public void Open(AppId requester, AppId target)
        {
            if (_activeAppId == requester)
                Open(target);
        }

        public void Open(AppId app)
        {
            if (app == _activeAppId) return;

            UserControl targetApp;

            if (_runningApps.TryGetValue(app, out var runningApp))
            {
                targetApp = runningApp;
            } else if (_registeredApps.TryGetValue(app, out var factory))
            {
                IAppContext context = new AppContext(this, app);
                UserControl view = factory(context);

                _runningApps.Add(app, view);
                targetApp = view;
            } else return;

            DeactivateCurrent();

            _shellNavigator.NavigateTo(targetApp);
            _activeAppId = app;

            if (targetApp is IAppLifecycle targetAppLifecycle)
                targetAppLifecycle.OnActivated();
        }

        public void Close(AppId app)
        {
            if (_runningApps.TryGetValue(app, out var view))
            {
                if (    view is IAppLifecycle viewLifecycle)
                    viewLifecycle.OnClosed();

                _runningApps.Remove(app);
                GoHome(app);
            }
        }
        
        public void GoHome(AppId requester)
        {
            if (requester != _activeAppId) return;

            GoHome();
        }

        public void GoHome()
        {
            DeactivateCurrent();
            _shellNavigator.GoHome();
            _activeAppId = null;
        }

        private void DeactivateCurrent()
        {
            if (_activeAppId is { } current &&
                _runningApps.TryGetValue(current, out var activeApp) &&
                    activeApp is IAppLifecycle activeAppLifecycle)
                activeAppLifecycle.OnDeactivated();
        }
    }
}
