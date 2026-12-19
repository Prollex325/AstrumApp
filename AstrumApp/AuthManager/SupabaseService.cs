using AstrumApp.Models;
using AstrumApp.Services.Configuration;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Supabase;
using Supabase.Gotrue;
using System.Diagnostics;
using AstrumApp.Shell;
using static Supabase.Postgrest.Constants;
using SupabaseClient = Supabase.Client;

namespace AstrumApp.AuthManager
{
    public partial class SupabaseService
    {
        public SupabaseClient? Client { get; private set; }

        private AvatarStorageService? _avatarStorage;
        private Dictionary<string, object> _userMetadata = new();

        public async Task<List<Announcement>> LoadAnnouncementsAsync()
        {
            if (Client == null) return new();
            var response = await Client.From<Announcement>().Get();

            var announcements = response.Models;
            return announcements;
        }

        public string? GetAnnouncementImageUrl(string imagePath)
        {
            if (Client == null) return null;
            if (string.IsNullOrWhiteSpace(imagePath)) return null;

            return Client.Storage
                .From("announcements")
                .GetPublicUrl(imagePath);
        }

        public bool PrepareClient(bool rememberMe = true)
        {
            var config = PublicAppConfig.Load();

            var url = Environment.GetEnvironmentVariable("SUPABASE_URL")
                ?? config.SupabaseUrl;

            var key = Environment.GetEnvironmentVariable("SUPABASE_KEY")
                ?? config.SupabaseKey;

            try
            {
                Client = new SupabaseClient(url, key, new SupabaseOptions
                {
                    AutoRefreshToken = true,
                    AutoConnectRealtime = false
                });

                if (rememberMe)
                {
                    SessionStorage storage = App.AccountManager.CreateStorage();
                    Client.Auth.SetPersistence(storage);
                }

                return true;
            } catch (Exception ex) {
                Debug.WriteLine($"[Supabase] PrepareClient failed: {ex}");
                return false;
            }
        }

        public async Task<User?> RestoreSessionAsync()
        {
            if (Client == null) return null;

            Client.Auth.LoadSession();

            await Client.InitializeAsync();

            return Client.Auth.CurrentUser;
        }

        public async Task<bool> CheckConnectionAsync()
        {
            if (Client == null)
                return false;

            try
            {
                var settings = await Client.Auth.Settings()
                    .WaitAsync(TimeSpan.FromSeconds(5));

                return settings != null;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Ошибка подключения к Supabase: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> ActivateAccountAsync(string? userId, string message)
        {
            bool res = PrepareClient();
            if (res)
            {
                User? user = await RestoreSessionAsync();
                if (App.Current.MainWindow is MainWindow window)
                {
                    if (userId == null) window.NavigateToAuth(Apps.Authentication.NavigationPage.Login, message);
                    else
                    {
                        if (user != null)
                        {
                            window.NavigateToMain();
                            await ApplyUserAsync(user);
                        }
                        else return false;
                    }
                    return true;
                }
                else return false;
            }
            else return false;
        }

        public async Task<List<WinterGiftModel>> GetWinterGiftsAsync()
        {
            if (Client == null) return new List<WinterGiftModel>();

            var response = await Client.Rpc("get_available_winter_gifts", null);

            return JsonConvert.DeserializeObject<List<WinterGiftModel>>(response.Content ?? "[]") ?? new List<WinterGiftModel>();
        }

        public async Task<JObject> ClaimWinterGiftAsync(Guid giftId)
        {
            var response = await Client.Rpc(
                "claim_winter_gift",
                new Dictionary<string, object>
                {
            { "p_gift_id", giftId.ToString() }
                });

            return JObject.Parse(response.Content
                ?? throw new Exception("Пустой ответ сервера"));
        }

        public async Task<List<MusicTrack>> GetTracksAsync()
        {
            if (Client == null) return new();

            var response = await Client
                .From<MusicTrack>()
                .Where(x => x.IsActive == true)
                .Order(x => x.SortOrder, Ordering.Ascending)
                .Get();

            return response.Models;
        }
    }
}
