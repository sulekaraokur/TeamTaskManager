namespace TeamTaskManager.API.DTOs;

public class UpdateTaskRequest
{
    public string Title { get; set;} = string.Empty;
    public string Description {get; set;} =string.Empty;
    public string Status { get; set; } = "todo";
    public string Priority { get; set; } = "Medium";
    public DateTime? DueDate { get; set; }
    public int? AssignedUserId { get; set; }
}
