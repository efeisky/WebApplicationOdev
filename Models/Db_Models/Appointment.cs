using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplicationOdev.Models.Db_Models
{
    [Table("randevu")]
    public class Appointment
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        // Müşteri Bilgileri
        [Required]
        [Column("musteri_ad")]
        public string CustomerFirstName { get; set; } = null!;

        [Required]
        [Column("musteri_soyad")]
        public string CustomerLastName { get; set; } = null!;

        [Column("musteri_email")]
        public string? CustomerEmail { get; set; }

        [Column("musteri_telefon")]
        public string? CustomerPhone { get; set; }

        // İlişkiler
        [Required]
        [Column("calisan_id")]
        public int RequestedEmployeeId { get; set; }

        [Required]
        [Column("servis_id")]
        public int RequestedServiceId { get; set; }

        // Randevu Zamanı
        [Required]
        [Column("talep_tarih", TypeName = "date")]
        public DateOnly RequestedDate { get; set; }

        [Required]
        [Column("talep_saat", TypeName = "time without time zone")]
        public TimeOnly RequestedTime { get; set; }

        // Durum & Zamanlar
        [Column("onay_zaman", TypeName = "timestamp without time zone")]
        public DateTime? ApproveTimestamp { get; set; }

        [Required]
        [Column("durum")]
        public AppointmentStatus Status { get; set; }

        [Required]
        [Column("olusturma_zaman", TypeName = "timestamp without time zone")]
        public DateTime CreateTimestamp { get; set; } = DateTime.Now;
    }

    public enum AppointmentStatus
    {
        Beklemede,
        Onaylandi,
        IptalEdildi
    }
}
