using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplicationOdev.Models.Db_Models
{
    [Table("calisan_mesai")]
    public class EmployeeShift
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [Column("calisan_id")]
        public int EmployeeId { get; set; }

        [Required]
        [Column("hafta_gun")]
        public int WorkingDay { get; set; }

        [Required]
        [Column("baslangic_saat", TypeName = "time without time zone")]
        public TimeSpan StartTime { get; set; }

        [Required]
        [Column("bitis_saat", TypeName = "time without time zone")]
        public TimeSpan EndTime { get; set; }
    }
}
