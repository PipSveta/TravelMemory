using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TravelMemory.Models
{
    [Table("visit_dates", Schema = "public")]
    public class VisitDate
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [Column("city_id")]
        public int CityId { get; set; }

        [Required]
        [Column("visit_date", TypeName = "date")]
        public DateTime VisitDateValue { get; set; }

        [StringLength(250)]
        [Column("title")]
        public string Title { get; set; }

        [Column("notes")]
        public string Notes { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; }

        [ForeignKey(nameof(CityId))]
        public virtual City City { get; set; }

        public virtual ICollection<MediaItem> MediaItems { get; set; } = new HashSet<MediaItem>();
    }
}