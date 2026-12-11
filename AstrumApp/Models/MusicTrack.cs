using System;
using System.Collections.Generic;
using System.Text;
using Supabase.Postgrest.Models;
using Supabase.Postgrest.Attributes;

namespace AstrumApp.Models
{
    [Table("music_tracks")]
    public class MusicTrack : BaseModel
    {
        [PrimaryKey("id")]
        public Guid Id { get; set; }

        [Column("title")]
        public string Title { get; set; } = string.Empty;

        [Column("author")]
        public string Author { get; set; } = string.Empty;

        [Column("file_path")]
        public string FilePath { get; set; } = string.Empty;

        [Column("license")]
        public string? License { get; set; }
        [Column("license_url")]
        public string? LicenseUrl { get; set; }

        [Column("source_url")]
        public string? SourceUrl { get; set; }

        [Column("sort_order")]
        public int SortOrder { get; set; }

        [Column("is_active")]
        public bool IsActive { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; }

        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; }
    }
}
