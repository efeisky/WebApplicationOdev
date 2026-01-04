using WebApplicationOdev.Models.Db_Models;
using WebApplicationOdev.Models.Employee;

namespace WebApplicationOdev.Models.ViewModels
{
    public class AdminPageVM
    {
        public List<Service> Services { get; set; } = [];
        public List<EmployeeWithShift> Employees { get; set; } = [];
    }
}
