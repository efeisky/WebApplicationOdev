using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplicationOdev.Models.Db_Models
{
    [Table("servis")]
    public class Service
    {
        [Key]
        [Column("id")]
        [Required]
        public int Id { get; set; }

        [Column("servis_ad")]
        [Required]
        public string ServiceName { get; set; } = null!;

        [Column("sure_dakika")]
        [Required]
        public decimal ServiceDuration { get; set; }

        [Column("fiyat")]
        [Required]
        public decimal ServicePrice { get; set; }


        [Column("aktif")]
        [Required]
        public bool IsActive { get; set; }
    }
}
