using TeamTaskManager.API.Entities;

namespace TeamTaskManager.API.Interfaces;

public interface IPermissionService
{
    /// <summary>
    /// Checks if a user has a specific minimum role in a project.
    /// ADMIN (1) > MANAGER (2) > MEMBER (3)
    /// </summary>
    Task<bool> HasProjectPermissionAsync(int userId, int projectId, ProjectRole minimumRole);

    /// <summary>
    /// Checks if a user is the only ADMIN of a project.
    /// </summary>
    Task<bool> IsOnlyAdminAsync(int userId, int projectId);
    
    /// <summary>
    /// Gets the role of a user in a project.
    /// </summary>
    Task<ProjectRole?> GetUserRoleAsync(int userId, int projectId);
}
