using System;
using System.Collections.Generic;
using System.Text;

namespace AstrumApp.Core.Applications
{
    public interface IAppContext
    {
        void Close();
        void GoHome();
        void Open(AppId appId);
    }
}
