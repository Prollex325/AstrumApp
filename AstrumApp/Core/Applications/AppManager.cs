using AstrumApp.Shell.Navigation;
using System.Diagnostics;
using System.Windows.Controls;
using System.Windows.Threading;

namespace AstrumApp.Core.Applications
{
    internal class AppManager
    {
        public event Action? ActiveAppChanged;
        public AppId? ActiveAppId => _activeAppId;

        private readonly ShellNavigator _shellNavigator;
        private readonly AppDiscovery _appDiscovery;
        private readonly Dictionary<AppId, IAppModule> _registeredApps = new();
        private readonly Dictionary<AppId, UserControl> _runningApps = new();
        private AppId? _activeAppId;
        private bool _isNavigating;

        public AppManager(ShellNavigator navigator)
        {
            _shellNavigator = navigator;
            _appDiscovery = new();

            Initialize();
        }

        public async Task OpenAsync(AppId requester, AppId target)
        {
            if (_activeAppId == requester)
                await OpenAsync(target);
        }

        public async Task OpenAsync(AppId app)
        {
            if (app == _activeAppId || _isNavigating) return;
            
            UserControl targetApp;
            bool loadingShown = false;
            _isNavigating = true;

            try
            {
                if (_runningApps.TryGetValue(app, out var runningApp))
                {
                    targetApp = runningApp;
                }
                else if (_registeredApps.TryGetValue(app, out var module))
                {
                    loadingShown = true;
                    await _shellNavigator.ShowAppLoadingAsync(module.Name, module.Icon);

                    await Dispatcher.Yield(DispatcherPriority.Background);

                    IAppContext context = new AppContext(this, app);
                    UserControl view = module.CreateView(context);

                    _runningApps.Add(app, view);
                    targetApp = view;
                }
                else return;

                DeactivateCurrent();

                _shellNavigator.NavigateTo(targetApp);
                _activeAppId = app;

                if (targetApp is IAppLifecycle targetAppLifecycle)
                    targetAppLifecycle.OnActivated();

                ActiveAppChanged?.Invoke();
            } catch (Exception ex)
            {
                Debug.WriteLine(ex);
            }
            finally
            {
                try
                {
                    if (loadingShown)
                        await _shellNavigator.HideAppLoadingAsync();
                }
                finally
                {
                    _isNavigating = false;
                }
            }
        }

        public void Close(AppId app)
        {
            if (_isNavigating) return;

            try
            {
                if (_runningApps.TryGetValue(app, out var view))
                {
                    _isNavigating = true;
                    if (view is IAppLifecycle viewLifecycle)
                        viewLifecycle.OnClosed();

                    _runningApps.Remove(app);

                    if (_activeAppId == app)
                        GoHomeCore();
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
            }
            finally
            {
                _isNavigating = false;
            }
        }


        public void GoHome(AppId requester)
        {
            if (requester != _activeAppId) return;

            GoHome();
        }

        public void GoHome()
        {
            if (_isNavigating || _activeAppId == null) return;

            _isNavigating = true;

            try
            {
                GoHomeCore();
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
            }
            finally
            {
                _isNavigating = false;
            }
        }


        private void Initialize()
        {
            IEnumerable<IAppModule> modules = _appDiscovery.Discover();

            foreach (IAppModule module in modules)
            {
                Register(module);
            }
        }

        private void Register(IAppModule module)
        {
            _registeredApps.Add(module.Id, module);
        }

        private void GoHomeCore()
        {
            DeactivateCurrent();
            _shellNavigator.GoHome();
            _activeAppId = null;

            ActiveAppChanged?.Invoke();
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
