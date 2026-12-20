using System;
using System.Collections.Generic;
using System.Text;
using System.Reflection;
using System.Diagnostics;

namespace AstrumApp.Core.Applications
{
    internal class AppDiscovery
    {
        public IEnumerable<IAppModule> Discover()
        {
            Assembly assembly = Assembly.GetExecutingAssembly();
            Type[] types = assembly.GetTypes();
            List<IAppModule> modules = new();
            
            foreach (Type type in types)
            {
                if (type.IsClass && !type.IsAbstract && typeof(IAppModule).IsAssignableFrom(type))
                {
                    object? instance = Activator.CreateInstance(type);
                    if (instance is IAppModule module)
                        modules.Add(module);
                }
            }

            return modules;
        }
    }
}
