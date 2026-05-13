using System.ComponentModel.DataAnnotations.Schema;

namespace TeamTaskManager.API.Entities;

public class ProjectMember
{
    public int UserId { get; set; }
    public int ProjectId { get; set; }
    
    public ProjectRole Role { get; set; } = ProjectRole.MEMBER;

    [ForeignKey("UserId")]
    public User User { get; set; } = null!;

    [ForeignKey("ProjectId")]
    public Project Project { get; set; } = null!;
}
