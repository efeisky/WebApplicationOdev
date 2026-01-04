using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplicationOdev.Models.Db_Models
{
    [Table("randevu_degerlendirme")]
    public class AppointmentReview
    {

        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [Column("randevu_id")]
        public int AppointmentId { get; set; }

        [Required]
        [Column("puan")]
        public decimal Score { get; set; }

        [Column("yorum")]
        public string? Comment { get; set; }

        [Required]
        [Column("olusturma_zaman", TypeName = "timestamp without time zone")]
        public DateTime CreateTimestamp { get; set; }
    }
}
