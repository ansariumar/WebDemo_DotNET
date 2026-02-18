using WebDemo.Modules.Projects.Models;
using WebDemo.Modules.Tasks.Models;

namespace WebDemo.Modules.Users.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Email { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string? LastName { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public bool IsActive { get; set; }

        public ICollection<Project> OwnedProjects { get; set; } = [];
        public ICollection<TaskItem> AssignedTasks { get; set; } = [];

    }
}
