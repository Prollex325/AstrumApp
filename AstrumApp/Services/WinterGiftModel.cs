using System;
using System.Collections.Generic;
using System.Text;

namespace AstrumApp.Services
{
    using Newtonsoft.Json;

    public class WinterGiftModel
    {
        [JsonProperty("id")]
        public Guid Id { get; set; }

        [JsonProperty("user_id")]
        public Guid? UserId { get; set; }

        [JsonProperty("gift_type")]
        public string Type { get; set; } = "";

        [JsonProperty("reward_type")]
        public string RewardType { get; set; } = "";

        [JsonProperty("reward_id")]
        public string? RewardId { get; set; }

        [JsonProperty("reward_name")]
        public string RewardName { get; set; } = "";

        [JsonProperty("reward_description")]
        public string? RewardDescription { get; set; }

        [JsonProperty("available_at")]
        public DateTimeOffset AvailableAt { get; set; }

        [JsonProperty("expires_at")]
        public DateTimeOffset? ExpiresAt { get; set; }
    }
}
