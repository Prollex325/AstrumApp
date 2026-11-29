using System;
using System.Collections.Generic;
using System.Text;
using System.IO;

namespace AstrumApp.Services
{
    internal class DecorationService
    {
        public void EquipDecoration(string? value)
        {
            string decoration = string.IsNullOrEmpty(value)
                                ? "none"
                                : Path.GetFileNameWithoutExtension(value);

            App.AccountManager.SaveDecorationToCache(decoration);
            _ = App.Supabase.EquipDecoration(decoration);
        }
    }
}
