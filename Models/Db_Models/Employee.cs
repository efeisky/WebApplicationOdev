using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplicationOdev.Models.Db_Models
{
    [Table("calisan")]
    public class Employee
    {
        [Key]
        [Column("id")]
        [Required]
        public int Id { get; set; }

        [Column("kullanici_kod")]
        [Required]
        public string EmployeeCode { get; set; } = null!;

        [Column("uzmanlik")]
        [Required]
        public string EmployeeProfession { get; set; } = null!;

        [Column("aktif")]
        [Required]
        public bool IsActive { get; set; }
    }
}
