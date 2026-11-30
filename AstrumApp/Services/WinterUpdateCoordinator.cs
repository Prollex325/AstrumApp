using System;
using System.Collections.Generic;
using System.Text;
using System.IO;

namespace AstrumApp.Services
{
    public enum Events
    {
        GarlandEvent,
        ChristmasTreeEvent
    }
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

        public void StartEvent(Events wEvent)
        {
            if (App.Current.MainWindow is MainWindow window)
                window.StartEvent();
            switch (wEvent)
            {
                case Events.ChristmasTreeEvent:
                    break;
                case Events.GarlandEvent:
                    break;
            }
        }

        public void EndEvent(Events wEvent)
        {
            switch (wEvent)
            {
                case Events.ChristmasTreeEvent:
                    break;
                case Events.GarlandEvent:
                    break;
            }
        }
    }
}
