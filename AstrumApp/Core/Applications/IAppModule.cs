using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Controls;

namespace AstrumApp.Core.Applications
{
    internal interface IAppModule
    {
        AppId Id { get; }
        string Name { get; }
        string Icon { get; }
        UserControl CreateView(IAppContext context);
    }
}
