using System;
using System.Collections.Generic;
using System.Text;

namespace AstrumApp.Core.Applications
{
    internal class AppContext : IAppContext
    {
        private readonly AppManager _appManager;
        private readonly AppId _appId;

        public AppContext(AppManager manager, AppId appId)
        {
            _appManager = manager;
            _appId = appId;
        }

        public void Close()
        {
            _appManager.Close(_appId);
        }
        
        public void GoHome()
        {
            _appManager.GoHome(_appId);
        }

        public Task Open(AppId appId)
        {
            return _appManager.OpenAsync(_appId, appId);
        }
    }
}
