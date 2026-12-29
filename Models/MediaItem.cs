using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TravelMemory.Models
{
    [Table("media_items", Schema = "public")]
    public class MediaItem
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [Column("visit_date_id")]
        public int VisitDateId { get; set; }

        [Required]
        [StringLength(32)]
        [Column("media_type")]
        public string MediaType { get; set; } // "photo" or "video"

        [Required]
        [StringLength(500)]
        [Column("file_path")]
        public string FilePath { get; set; }

        [StringLength(150)]
        [Column("uploaded_by")]
        public string UploadedBy { get; set; }

        [StringLength(500)]
        [Column("caption")]
        public string Caption { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; }

        [ForeignKey(nameof(VisitDateId))]
        public virtual VisitDate VisitDate { get; set; }
    }
}