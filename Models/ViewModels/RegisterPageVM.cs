using System.ComponentModel.DataAnnotations;

namespace WebApplicationOdev.Models.ViewModels
{
    public class RegisterPageVM
    {
        [Required]
        public string FirstName { get; set; } = null!;

        [Required]
        public string LastName { get; set; } = null!;

        [Required, EmailAddress]
        public string Email { get; set; } = null!;

        public string? Phone { get; set; }

        [Required, MinLength(6)]
        public string Password { get; set; } = null!;
    }
}
