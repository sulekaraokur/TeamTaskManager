using TeamTaskManager.API.Entities;

namespace TeamTaskManager.API.DTOs;

public record AddProjectMemberRequest(int UserId, ProjectRole Role);
public record UpdateProjectRoleRequest(ProjectRole NewRole);
