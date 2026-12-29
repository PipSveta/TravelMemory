using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TravelMemory.Models
{
    [Table("cities", Schema = "public")]
    public class City
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [Column("country_id")]
        public int CountryId { get; set; }

        [Required]
        [StringLength(150)]
        [Column("name")]
        public string Name { get; set; }

        [Column("notes")]
        public string Notes { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; }

        [ForeignKey(nameof(CountryId))]
        public virtual Country Country { get; set; }

        public virtual ICollection<VisitDate> VisitDates { get; set; } = new HashSet<VisitDate>();
    }
}