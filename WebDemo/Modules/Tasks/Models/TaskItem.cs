using WebDemo.Modules.Projects.Models;
using WebDemo.Modules.Users.Models;

namespace WebDemo.Modules.Tasks.Models
{
    public class TaskItem
    {
        public int Id { get; set; }
        public string Title { get; set; } = String.Empty;
        public string Description { get; set; } = String.Empty;
        public TaskPriority Priority { get; set; } = TaskPriority.Medium;
        public TaskStatus Status { get; set; } = TaskStatus.Todo;
        public DateTime? DueDate { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public DateTime? CompletedAt { get; set; }

        public int ProjectId { get; set; }
        public int? AssignedToUserId { get; set; }

        public Project Project { get; set; } = null!;
        public User? AssignedTo { get; set; } = null!;
    }

    public enum TaskPriority
    {
        Low,
        Medium,
        High,
        Cirtical
    }

    public enum TaskStatus
    {
        Todo,
        InProgress,
        Review,
        Done
    }
}
