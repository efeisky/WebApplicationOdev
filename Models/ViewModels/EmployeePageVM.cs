namespace WebApplicationOdev.Models.ViewModels
{
    public class AppointmentItemVm
    {
        public int AppointmentId { get; set; }

        public DateTime? CreatedDate { get; set; }
        public DateOnly Date { get; set; }
        public TimeOnly Time { get; set; }

        public string ServiceName { get; set; } = null!;

        public string CustomerFullName { get; set; } = null!;
        public bool isApproved { get; set; } = false;
        public decimal? ReviewScore { get; set; }
        public string? ReviewComment { get; set; }
    }

    public class EmployeeAppointmentsVm
    {
        public List<AppointmentItemVm> PendingApproval { get; set; } = new();
        public List<AppointmentItemVm> WaitingTime { get; set; } = new();
        public List<AppointmentItemVm> Completed { get; set; } = new();
    }
}
