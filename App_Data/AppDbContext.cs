using Microsoft.EntityFrameworkCore;
using WebApplicationOdev.Models.Db_Models;

namespace WebApplicationOdev.App_Data
{
    public class AppDbContext: DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options): base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Service> Services { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<EmployeeShift> EmployeeShifts { get; set; }
        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<AppointmentReview> AppointmentsReviews { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Appointment>()
                .Property(x => x.Status)
                .HasConversion(
                    v =>
                        v == AppointmentStatus.Beklemede ? "Beklemede" :
                        v == AppointmentStatus.Onaylandi ? "Onaylandı" :
                        v == AppointmentStatus.IptalEdildi ? "İptal Edildi" :
                        "Beklemede",
                    v =>
                        v == "Beklemede" ? AppointmentStatus.Beklemede :
                        v == "Onaylandı" ? AppointmentStatus.Onaylandi :
                        v == "İptal Edildi" ? AppointmentStatus.IptalEdildi :
                        AppointmentStatus.Beklemede
                );

            base.OnModelCreating(modelBuilder);

        }
    }
}
