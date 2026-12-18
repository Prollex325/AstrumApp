using AstrumApp.Controls.Seasonal;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Windows;

namespace AstrumApp.Services
{
    public enum Events
    {
        None,
        GarlandEvent,
        WinterTreeEvent
    }
    public class WinterUpdateCoordinator
    {
        public bool CanOpenGift { get; set; } = true;
        public List<GiftData> AvailableGifts { get; private set; } = new List<GiftData>();
        private MainWindow MainWindow => App.Current.MainWindow as MainWindow ?? throw new InvalidOperationException("MainWindow ещё не создано");

        private DecorationService _decorationService = new();
        private Events _activeEvent = Events.None;
        private Events _pendingEvent = Events.None;
        private bool _isEventScheduled = false;

        public async Task Initialize()
        {
            var astri = MainWindow.AstriControl;

            astri.EventAccepted += (s, e) => { StartEvent(_pendingEvent); };
            astri.EventDeclined += (s, e) => 
            {
                HideAstri(astri);
                CanOpenGift = true;
            };
            astri.RewardClaimRequested += OnRewardClaimRequested;
            MainWindow.WinterTree.RewardClaimRequested += OnWinterGiftClaimRequested;

            Restore();
        }

        public void Restore()
        {
            if (IsWinterAvailable()) RestoreWinterState();
        }

        public async Task LoadGifts()
        {
            AvailableGifts = await LoadGiftsFromSupabase();
            MainWindow.WinterTree.CreateGifts(AvailableGifts);
        }

        public void EquipDecoration(string? value)
        {
            _decorationService.EquipDecoration(value);
        }

        public void CheckForEvent()
        {
            if (_isEventScheduled) return;

            if (!CanOpenGift)
            {
                _ = ScheduleNextEvent(20);
                return;
            }

            Events nextEvent = GetNextEvent();
            if (nextEvent == Events.None) return;
            CanOpenGift = false;

            string dialogueText = string.Empty;
            string buttonText = string.Empty;
            if (nextEvent == Events.GarlandEvent)
            {
                dialogueText = "Смотри, сколько снега! Кажется, зима уже добралась до Astrum. Только чего-то здесь не хватает... Поможешь мне зажечь праздничные огни?";
                buttonText = "Зажжём огни!";
            }
            else if (nextEvent == Events.WinterTreeEvent)
            {
                dialogueText = "Как же уютно стало с гирляндой! Кстати, я нашел коробку с ёлочными игрушками. Давай украсим нашу ёлочку?";
                buttonText = "Давай украсим!";
            }

            _pendingEvent = nextEvent;

            ShowEventDialogue(dialogueText, buttonText);
        }

        public void StartEvent(Events wEvent)
        {
            if (wEvent == Events.None)
            {
                HideAstri(MainWindow.AstriControl);
                return;
            }
            _activeEvent = wEvent;
            CanOpenGift = false;

            MainWindow.StartEvent();
            HideAstri(MainWindow.AstriControl);

            switch (wEvent)
            {
                case Events.WinterTreeEvent:
                    _ = MainWindow.WinterTreeControl.StartEvent();
                    break;
                case Events.GarlandEvent:
                    MainWindow.StartGarlandEvent();
                    break;
            }
        }

        public void CompleteGameplay()
        {
            if (_activeEvent == Events.None)
            {
                HideAstri(MainWindow.AstriControl);
                return;
            }
            switch (_activeEvent)
            {
                case Events.WinterTreeEvent:
                    ShowAstriGift("winter_wreath", "Новогодний венок");
                    break;
                case Events.GarlandEvent:
                    MainWindow.ReplaceEventGarland();
                    ShowAstriGift("winter_frost", "Морозная рамка");
                    break;
            }
        }

        public void ShowAstriGift(string rewardId, string rewardName)
        {
            GiftData gift = new GiftData
            {
                Type = (GiftType)Random.Shared.Next(1, 4),
                RewardType = RewardType.AvatarDecoration,
                RewardId = rewardId,
                RewardName = rewardName
            };

            var astri = MainWindow.AstriControl;
            astri.Visibility = Visibility.Visible;
            astri.Opacity = 1;
            astri.CreateGift(gift);
            astri.State = AstriState.Gift;
            astri.Show();
        }

        public bool HasReward(string rewardId)
        {
            return App.Session.Profile.AvatarDecorationsUnlocked?.Contains(rewardId) ?? false;
        }

        public string? GetTreePath()
        {
            var _activeID = App.Session.UserId;
            if (_activeID == null) return null;

            Directory.CreateDirectory(Path.Combine(AppPaths.WinterFolder, _activeID));
            string profilePath = Path.Combine(AppPaths.WinterFolder, _activeID, "tree.json");

            return profilePath;
        }

        public void ScheduleReset()
        {
            _isEventScheduled = false;
            CanOpenGift = true;
        }

        public async Task ScheduleNextEvent(long delay)
        {
            if (_isEventScheduled) return;

            _isEventScheduled = true;

            await Task.Delay(TimeSpan.FromSeconds(delay));

            _isEventScheduled = false;

            CheckForEvent();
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

        private bool IsWinterAvailable()
        {
            DateTimeOffset start = new DateTimeOffset(2026, 11, 29, 0, 0, 0, TimeSpan.Zero);

            DateTimeOffset end = new DateTimeOffset(2027, 1, 15, 0, 0, 0, TimeSpan.Zero);

            DateTimeOffset now = DateTimeOffset.UtcNow;

            return now >= start && now < end;
        }

        private void RestoreWinterState()
        {
            HideAstri(MainWindow.Astri);
            if (HasReward("winter_frost") && App.SettingsService.GarlandEnabled) MainWindow.ShowGarland();
            else MainWindow.HideGarland();
            if (HasReward("winter_wreath")) MainWindow.ShowTree();
            else MainWindow.HideTree();
        }

        private void ShowEventDialogue(string dialogueText, string buttonText, bool cancelButton = true)
        {
            var astri = MainWindow.AstriControl;
            astri.SetDialogue(dialogueText, buttonText);
            astri.Visibility = Visibility.Visible;
            astri.Opacity = 1;
            astri.State = AstriState.Dialogue;
            astri.Show(cancelButton);
        }

        private Events GetNextEvent()
        {
            bool garlandEventCompleted = HasReward("winter_frost");
            bool winterTreeEventCompleted = HasReward("winter_wreath");

            if (!garlandEventCompleted) return Events.GarlandEvent;
            if (!winterTreeEventCompleted) return Events.WinterTreeEvent;
            return Events.None;
        }

        private void EndEvent()
        {
            MainWindow.EndEvent();
            CanOpenGift = true;

            if (_activeEvent == Events.GarlandEvent)
            {
                _ = ScheduleNextEvent(50);   
            } else
            {
                ShowEventDialogue("Посмотри, как уютно стало! Теперь гирлянда сияет, ёлочка наряжена, и всё готово к празднику. Спасибо, что помог мне создать новогоднее настроение! ✨\r\n\r\nИ не забывай заглядывать под ёлочку. Ведь чудеса только начинаются!",
                    "Жду чудес!", false);
            }

            _activeEvent = Events.None;
        }

        private void HideAstri(AstriControl astri)
        {
            _pendingEvent = Events.None;
            var animation = astri.Hide();
            animation.Completed += (s, args) =>
            {
                //astri.Visibility = Visibility.Collapsed;
                //astri.Opacity = 0;
            };
        }

        private async void OnWinterGiftClaimRequested(object? sender, EventArgs e)
        {
            if (sender is GiftOpeningControl gift)
            {
                try
                {
                    GiftData data = gift.GetData();
                    var result = await App.Supabase.ClaimWinterGiftAsync(data.Id);

                    bool success = result["success"]?.Value<bool>() ?? false;

                    var decorations = result["avatar_decorations_unlocked"]?.ToObject<HashSet<string>>();

                    if (success)
                    {
                        if (decorations == null)
                            throw new InvalidOperationException("Награда не получена");

                        App.Session.Profile.AvatarDecorationsUnlocked = decorations;
                        SaveUnlockedDecorationsToCache(decorations);

                        await gift.CompleteClaimAsync();

                        MainWindow.Main.Children.Remove(gift);

                        AvailableGifts.RemoveAll(g => g.Id == data.Id);

                        MainWindow.WinterTree.CreateGifts(AvailableGifts);
                        CanOpenGift = true;
                    }
                    else
                    {
                        gift.FailedClaim();
                    }
                } catch
                {
                    gift.FailedClaim();
                }
            }
        }

        private async void OnRewardClaimRequested(object? sender, EventArgs e)
        {
            if (sender is not GiftOpeningControl gift)
                return;

            if (gift.GetRewardType() != RewardType.Message)
            {
                try
                {
                    string eventId = string.Empty;
                    switch (_activeEvent)
                    {
                        case Events.WinterTreeEvent:
                            eventId = "winter_tree";
                            break;
                        case Events.GarlandEvent:
                            eventId = "winter_garland";
                            break;
                    }
                    var decorations = await App.Supabase.ClaimDecorationRewardAsync(eventId);

                    if (decorations == null)
                        throw new InvalidOperationException("Награда не получена");

                    App.Session.Profile.AvatarDecorationsUnlocked = decorations;
                    SaveUnlockedDecorationsToCache(decorations);
                }
                catch (Exception ex)
                {
                    Debug.WriteLine(ex.ToString());
                    gift.FailedClaim();
                    return;
                }
            }

            await gift.CompleteClaimAsync();

            EndEvent();
        }

        private void SaveUnlockedDecorationsToCache(HashSet<string> unlocked)
        {
            var _activeID = App.Session.UserId;
            if (_activeID == null) return;

            Directory.CreateDirectory(Path.Combine(AppPaths.WinterFolder, _activeID));
            string profilePath = Path.Combine(AppPaths.WinterFolder, _activeID, "gifts.json");

            if (!File.Exists(profilePath))
                File.WriteAllText(profilePath, "{}");

            var data = JObject.Parse(File.ReadAllText(profilePath));

            data["decorations_unlocked"] = JArray.FromObject(unlocked);

            File.WriteAllText(profilePath, data.ToString());
        }
    }
}
