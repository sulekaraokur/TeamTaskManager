using Microsoft.EntityFrameworkCore;
using TeamTaskManager.API.Data;
using TeamTaskManager.API.Entities;
using TeamTaskManager.API.Interfaces;

namespace TeamTaskManager.API.Services;

public class PermissionService(AppDbContext context) : IPermissionService
{
    public async Task<bool> HasProjectPermissionAsync(int userId, int projectId, ProjectRole minimumRole)
    {
        var member = await context.ProjectMembers
            .FirstOrDefaultAsync(pm => pm.UserId == userId && pm.ProjectId == projectId);

        if (member == null) return false;

        // Role comparison: Lower numeric value means higher authority
        // ADMIN (1) <= MANAGER (2) <= MEMBER (3)
        return (int)member.Role <= (int)minimumRole;
    }

    public async Task<bool> IsOnlyAdminAsync(int userId, int projectId)
    {
        var adminCount = await context.ProjectMembers
            .CountAsync(pm => pm.ProjectId == projectId && pm.Role == ProjectRole.ADMIN);

        if (adminCount > 1) return false;

        var member = await context.ProjectMembers
            .FirstOrDefaultAsync(pm => pm.UserId == userId && pm.ProjectId == projectId);

        return member != null && member.Role == ProjectRole.ADMIN;
    }

    public async Task<ProjectRole?> GetUserRoleAsync(int userId, int projectId)
    {
        var member = await context.ProjectMembers
            .FirstOrDefaultAsync(pm => pm.UserId == userId && pm.ProjectId == projectId);

        return member?.Role;
    }
}
