using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplicationOdev.Models.Db_Models
{
    [Table("kullanici")]
    public class User
    {
        [Key]
        [Column("kod")]
        [Required]
        public string Id { get; set; } = null!;

        [Column("ad")]
        [Required]
        public string FirstName { get; set; } = null!;

        [Column("soyad")]
        [Required]
        public string LastName { get; set; } = null!;

        [Column("email")]
        [Required]
        public string Email { get; set; } = null!;

        [Column("password")]
        [Required]
        public string Password { get; set; } = null!;

        [Column("telefon")]
        [Required]
        public string Phone { get; set; } = null!;

        [Column("aktif")]
        [Required]
        public bool IsActive { get; set; }

        [Column("admin")]
        [Required]
        public bool IsAdmin { get; set; }
    }
}
