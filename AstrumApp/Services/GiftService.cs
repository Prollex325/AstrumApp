using AstrumApp.Controls.Seasonal;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace AstrumApp.Services
{
    internal class GiftService
    {
        public List<GiftData> AvailableGifts { get; private set; } = new List<GiftData>();

        public async Task LoadGifts()
        {
            AvailableGifts = await LoadGiftsFromSupabase();
        }
        private async Task<List<GiftData>> LoadGiftsFromSupabase()
        {
            var gifts = await App.Supabase.GetWinterGiftsAsync();
            List<GiftData> giftDataList = new List<GiftData>();

            foreach (var gift in gifts)
            {
                if (!Enum.TryParse<RewardType>(gift.RewardType, true, out var rewardType))
                {
                    Debug.WriteLine($"Неизвестный тип награды: {gift.RewardType}");
                    continue;
                }

                GiftData giftData = new GiftData
                {
                    Id = gift.Id,
                    Type = Enum.TryParse<GiftType>(gift.Type, true, out var giftType) ? giftType : GiftType.WinterBlue,
                    RewardType = rewardType,
                    RewardId = gift.RewardId ?? string.Empty,
                    RewardName = gift.RewardName,
                    RewardDescription = gift.RewardDescription ?? string.Empty,
                };

                giftDataList.Add(giftData);
            }
            return giftDataList;
        }
    }
}
