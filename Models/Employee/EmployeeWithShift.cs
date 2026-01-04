namespace WebApplicationOdev.Models.Employee
{
    public class EmployeeWithShift
    {
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; } = null!;
        public string EmployeePhone { get; set; } = null!;
        public string EmployeeEmail { get; set; } = null!;
        public string EmployeeCode { get; set; } = null!;
        public string Profession { get; set; } = null!;
        public bool IsActive { get; set; }

        public required List<EmployeeWorkingShift> WorkingDays { get; set; }
    }
}