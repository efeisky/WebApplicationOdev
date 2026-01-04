using System.Collections.Generic;

namespace WebApplicationOdev.Models.ViewModels
{
    public class HomeIndexVm
    {
        public List<ServiceInfo> Services { get; set; } = new();
        public List<EmployeeInfo> Employees { get; set; } = new();
    }

    public class ServiceInfo
    {
        public int ServiceId { get; set; }
        public string ServiceName { get; set; }
        public decimal Price { get; set; }
        public decimal DurationMinutes { get; set; }
    }

    public class EmployeeInfo
    {
        public string FullName { get; set; }
        public string EmployeeId { get; set; }

    }
}
