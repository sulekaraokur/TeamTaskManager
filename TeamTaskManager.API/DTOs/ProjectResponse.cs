using TeamTaskManager.API.Entities;

namespace TeamTaskManager.API.DTOs;

public class ProjectResponse
{
    public int Id { get; set; }
    public Guid PublicId { get; set; }
    public string Slug { get; set; } = string.Empty;
    public string ProjectKey { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public ProjectRole? MyRole { get; set; }
    public int TaskCount { get; set; }
    public int CompletedTaskCount { get; set; }
    public List<TaskItemDto> Tasks { get; set; } = new();
}

public class TaskItemDto
{
    public int Id { get; set; }
    public int ProjectId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Status { get; set; } = "todo";
    public string Priority { get; set; } = "Medium";
    public DateTime? DueDate { get; set; }
    public DateTime CreatedAt { get; set; }
    public int? AssignedUserId { get; set; }
}
