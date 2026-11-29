using System;
using System.Collections.Generic;
using System.Text;
using System.IO;

namespace AstrumApp.Services
{
    public class WinterUpdateCoordinator
    {
        private DecorationService _decorationService = new();
        public async Task ClaimDecoration()
        {
            var decorations = await App.Supabase.ClaimDecorationRewardAsync("winter_tree");
            App.Session.Profile.AvatarDecorationsUnlocked = decorations;
            App.AccountManager.SaveUnlockedDecorationsToCache(decorations);
        }

        public void EquipDecoration(string? value)
        {
            _decorationService.EquipDecoration(value);
        }
    }
}
