using WebDemo.Modules.Tasks.Models;
using WebDemo.Modules.Users.Models;

namespace WebDemo.Modules.Projects.Models
{
    public class Project
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public ProjectStatus Status { get; set; } = ProjectStatus.Planning;
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public int OwnerId { get; set; }


        public User Owner { get; set; } = null!;
        public ICollection<TaskItem> Tasks { get; set; } = [];


    }

    public enum ProjectStatus
    {
        Planning,
        Active,
        OnHold,
        Completed,
        Cancelled
    }
}
