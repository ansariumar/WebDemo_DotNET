using System.ComponentModel.DataAnnotations;

namespace WebDemo.Modules.Users.DTOs
{
    public class UpdateUserDto
    {
        [Required(ErrorMessage = "First name is required")]
        [StringLength(100, MinimumLength = 2)]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Last name is required")]
        [StringLength(100, MinimumLength = 2)]
        public string LastName { get; set; } = string.Empty;

        public bool IsActive { get; set; }
    }
}
