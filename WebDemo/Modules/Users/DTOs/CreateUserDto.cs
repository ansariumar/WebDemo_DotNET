using System.ComponentModel.DataAnnotations;

namespace WebDemo.Modules.Users.DTOs
{
    public class CreateUserDto
    {
        [Required(ErrorMessage ="Email Address is required")]
        [EmailAddress(ErrorMessage ="Invalid Email address")]
        public string Email { get; set; } = string.Empty;
        [Required(ErrorMessage ="FirstName is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage ="First Name must be between 2 to 100 characters")]
        public string FirtName { get; set; } = string.Empty;
        [Required(ErrorMessage ="Last Name is required")]
        [StringLength(100, MinimumLength = 2,  ErrorMessage ="Last Name must be between 2 to 100 characters")]
        public string LastName { get; set; } = string.Empty;
            
    }
}
