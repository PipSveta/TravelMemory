using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TravelMemory.Models
{
    [Table("countries", Schema = "public")]
    public class Country
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [StringLength(120)]
        [Column("name")]
        public string Name { get; set; }

        [StringLength(8)]
        [Column("iso_code")]
        public string IsoCode { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; }

        public virtual ICollection<City> Cities { get; set; } = new HashSet<City>();
    }
}