using System.ComponentModel.DataAnnotations;

namespace WebDemo.Modules.Users.DTOs
{
    public class PatchUserDto
    {
        [StringLength(100, MinimumLength = 2)]
        public string? FirstName { get; set; } 

        [StringLength(100, MinimumLength = 2)]
        public string? LastName { get; set; } 

        public bool? IsActive { get; set; }
    }
}
