using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TeamTaskManager.API.Entities;

public class Notification
{
    [Key]
    public int Id { get; set; }

    [Required]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string Message { get; set; } = string.Empty;

    public string Type { get; set; } = "info"; // task, alert, success, info

    public bool IsRead { get; set; } = false;

    public DateTime CreatedAt { get; set; } = TeamTaskManager.API.Helpers.DateTimeHelper.GetTurkeyTime();

    // Relationship to User
    [Required]
    public int UserId { get; set; }

    [ForeignKey("UserId")]
    public User User { get; set; } = null!;
}

public class ActivityEvent
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int ProjectId { get; set; }

    public int? TaskItemId { get; set; }

    public int? ActorUserId { get; set; }

    [Required]
    public string Type { get; set; } = "info"; // task_created, task_updated, task_assigned, comment_added, project_created

    [Required]
    public string Message { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = TeamTaskManager.API.Helpers.DateTimeHelper.GetTurkeyTime();
}

