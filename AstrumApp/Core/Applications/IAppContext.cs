using System;
using System.Collections.Generic;
using System.Text;

namespace AstrumApp.Core.Applications
{
    public interface IAppContext
    {
        void Close();
        void GoHome();
        Task Open(AppId appId);
    }
}
