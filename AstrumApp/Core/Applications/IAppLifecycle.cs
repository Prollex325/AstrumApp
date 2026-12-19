using System;
using System.Collections.Generic;
using System.Text;

namespace AstrumApp.Core.Applications
{
    public interface IAppLifecycle
    {
        void OnActivated();
        void OnDeactivated();
        void OnClosed();
    }
}
