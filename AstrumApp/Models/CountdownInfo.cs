using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace AstrumApp.Models
{

    [Table("countdowns")]
    public class CountdownInfo : BaseModel
    {
        [PrimaryKey("id")]
        public long Id { get; set; }

        [Column("title")]
        public string Title { get; set; } = string.Empty;

        [Column("target_date")]
        public DateTimeOffset TargetDate { get; set; }

        [Column("is_active")]
        public bool IsActive { get; set; }
    }
}
