using WebApplicationOdev.Models.Employee;

public class AddEmployeeDto
{
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public required string Password { get; set; }
    public required string Position { get; set; }
    public required string Phone { get; set; }
    public required string Email { get; set; }
    public required List<EmployeeWorkingShift> Days { get; set; }
}
public class EditEmployeeDto
{
    public int EmployeeId { get; set; }
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string Position { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Email { get; set; } = "";
    public required List<EmployeeWorkingShift> Days { get; set; }
}

public class ToggleEmployeeDto
{
    public int EmployeeId { get; set; }
    public bool IsActive { get; set; }
}

public class EmployeeIdDto
{
    public int EmployeeId { get; set; }
}
