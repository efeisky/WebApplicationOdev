using System.ComponentModel.DataAnnotations;

public class AppointmentCreate
{
    [Required]
    public string FirstName { get; set; }

    [Required]
    public string LastName { get; set; }

    [EmailAddress]
    public string? Email { get; set; }

    [Phone]
    public string? Phone { get; set; }

    [Required]
    public required string EmployeeCode { get; set; }

    [Required]
    public int ServiceDuration { get; set; }

    [Required]
    public DateTime RequestedDate { get; set; }

    [Required]
    public string RequestedTime { get; set; }

    [Required]
    public int ServiceId { get; set; }
}