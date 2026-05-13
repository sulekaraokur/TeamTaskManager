using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TeamTaskManager.API.DTOs;
using TeamTaskManager.API.Data;
using TeamTaskManager.API.Entities;
using TeamTaskManager.API.Interfaces;
using System.Text;

namespace TeamTaskManager.API.Controllers;

//[Authorize] etiketi sayesinde bu garson, elinde geçerli bir dijtal anahtarı(token)
//olmayan hiçbir müşterinin siparişini(isteklerini) mutfağa 
//iletmeyecek! Güvenlik devrede

[Authorize]
[ApiController]
[Route("api/[controller]")]

public class ProjectController : ControllerBase
{
    private readonly IProjectService _projectService;
    private readonly IPermissionService _permissionService;
    private readonly AppDbContext _context;

    public ProjectController(IProjectService projectService, IPermissionService permissionService, AppDbContext context)
    {
        _projectService = projectService;
        _permissionService = permissionService;
        _context = context;
    }

    private int GetCurrentUserId()
    {
        var claim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier) ?? User.FindFirst("sub");
        return claim != null ? int.Parse(claim.Value) : 0;
    }

    private async Task<(Project? Project, string? CanonicalKey)> ResolveProjectByKeyAsync(string projectKey)
    {
        if (!TryParseProjectKey(projectKey, out var slug, out var shortId))
            return (null, null);

        var project = await _projectService.GetBySlugAsync(slug);
        if (project == null) return (null, null);

        var expected = ShortId(project.PublicId);
        if (!string.Equals(expected, shortId, StringComparison.OrdinalIgnoreCase))
            return (null, null);

        return (project, BuildProjectKey(project.Slug, project.PublicId));
    }

    private static string BuildProjectKey(string slug, Guid publicId)
        => $"{slug}--{ShortId(publicId)}";

    private static bool TryParseProjectKey(string projectKey, out string slug, out string shortId)
    {
        slug = string.Empty;
        shortId = string.Empty;
        if (string.IsNullOrWhiteSpace(projectKey)) return false;

        var idx = projectKey.LastIndexOf("--", StringComparison.Ordinal);
        if (idx <= 0) return false;

        slug = projectKey[..idx];
        shortId = projectKey[(idx + 2)..];
        return !(string.IsNullOrWhiteSpace(slug) || string.IsNullOrWhiteSpace(shortId));
    }

    private static string ShortId(Guid publicId, int length = 8)
    {
        const string alphabet = "23456789abcdefghjkmnpqrstuvwxyz"; // 32 chars
        var bytes = publicId.ToByteArray();
        var sb = new StringBuilder();
        uint acc = 0;
        var bits = 0;

        foreach (var b in bytes)
        {
            acc = (acc << 8) | b;
            bits += 8;
            while (bits >= 5 && sb.Length < length)
            {
                bits -= 5;
                var i = (int)((acc >> bits) & 31);
                sb.Append(alphabet[i]);
            }
            if (sb.Length >= length) break;
        }

        while (sb.Length < length) sb.Append('x');
        return sb.ToString();
    }

    [HttpPost]
    public async Task<IActionResult> CreateProject([FromBody] CreateProjectRequest request)
    {
        var userId = GetCurrentUserId();
        if (userId == 0) return Unauthorized();

        var newProject = await _projectService.CreateProjectAsync(request.Name, request.Description, userId);
        return Ok(newProject); 
    }

    [HttpGet]
    public async Task<IActionResult> GetAllProjects()
    {
        var userId = GetCurrentUserId();
        if (userId == 0) return Unauthorized();

        // Return only projects user is a member of
        var projects = await _projectService.GetAllAsync(userId);
        
        var response = new List<ProjectResponse>();
        if (projects == null) return Ok(response);

        foreach (var p in projects)
        {
            if (p == null) continue;

            var role = await _permissionService.GetUserRoleAsync(userId, p.Id);
            var tasks = p.Tasks ?? new List<TaskItem>();
            
            response.Add(new ProjectResponse
            {
                Id = p.Id,
                PublicId = p.PublicId,
                Slug = p.Slug ?? string.Empty,
                ProjectKey = BuildProjectKey(p.Slug ?? "project", p.PublicId),
                Name = p.Name ?? "Untitled Project",
                Description = p.Description ?? string.Empty,
                CreatedAt = p.CreatedAt,
                MyRole = role ?? ProjectRole.MEMBER,
                TaskCount = tasks.Count,
                CompletedTaskCount = tasks.Count(t => t.Status == "done"),
                Tasks = tasks.Select(t => new TaskItemDto
                {
                    Id = t.Id,
                    ProjectId = t.ProjectId,
                    Title = t.Title ?? "Untitled Task",
                    Description = t.Description ?? string.Empty,
                    Status = t.Status,
                    Priority = t.Priority,
                    DueDate = t.DueDate,
                    CreatedAt = t.CreatedAt,
                    AssignedUserId = t.AssignedUserId
                }).ToList()
            });
        }
        
        return Ok(response);
    }

    [HttpGet("by-key/{projectKey}")]
    public async Task<IActionResult> GetProjectByKey([FromRoute] string projectKey)
    {
        var userId = GetCurrentUserId();
        if (userId == 0) return Unauthorized();

        var (project, canonical) = await ResolveProjectByKeyAsync(projectKey);
        if (project == null || canonical == null) return NotFound();

        if (!await _permissionService.HasProjectPermissionAsync(userId, project.Id, ProjectRole.MEMBER))
            return Forbid();

        var role = await _permissionService.GetUserRoleAsync(userId, project.Id);
        var tasks = project.Tasks ?? new List<TaskItem>();

        return Ok(new ProjectResponse
        {
            Id = project.Id,
            PublicId = project.PublicId,
            Slug = project.Slug ?? string.Empty,
            ProjectKey = canonical,
            Name = project.Name ?? "Untitled Project",
            Description = project.Description ?? string.Empty,
            CreatedAt = project.CreatedAt,
            MyRole = role ?? ProjectRole.MEMBER,
            TaskCount = tasks.Count,
            CompletedTaskCount = tasks.Count(t => t.Status == "done"),
            Tasks = tasks.Select(t => new TaskItemDto
            {
                Id = t.Id,
                ProjectId = t.ProjectId,
                Title = t.Title ?? "Untitled Task",
                Description = t.Description ?? string.Empty,
                Status = t.Status,
                Priority = t.Priority,
                DueDate = t.DueDate,
                CreatedAt = t.CreatedAt,
                AssignedUserId = t.AssignedUserId
            }).ToList()
        });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteProject(int id)
    {
        var userId = GetCurrentUserId();
        // Only ADMIN can delete project
        if (!await _permissionService.HasProjectPermissionAsync(userId, id, ProjectRole.ADMIN))
            return Forbid();

        await _projectService.DeleteProjectAsync(id);
        return Ok(new { message = "Proje başarıyla silindi." });
    }

    [HttpGet("{id}/members")]
    public async Task<IActionResult> GetMembers(int id)
    {
        var userId = GetCurrentUserId();
        // Any member can see the member list
        if (!await _permissionService.HasProjectPermissionAsync(userId, id, ProjectRole.MEMBER))
            return Forbid();

        var members = await _projectService.GetMembersAsync(id);
        return Ok(members);
    }

    [HttpGet("by-key/{projectKey}/members")]
    public async Task<IActionResult> GetMembersByKey([FromRoute] string projectKey)
    {
        var userId = GetCurrentUserId();
        if (userId == 0) return Unauthorized();

        var (project, _) = await ResolveProjectByKeyAsync(projectKey);
        if (project == null) return NotFound();

        if (!await _permissionService.HasProjectPermissionAsync(userId, project.Id, ProjectRole.MEMBER))
            return Forbid();

        var members = await _projectService.GetMembersAsync(project.Id);
        return Ok(members);
    }

    [HttpGet("by-key/{projectKey}/activity")]
    public async Task<IActionResult> GetActivityByKey([FromRoute] string projectKey, [FromQuery] int take = 20)
    {
        var userId = GetCurrentUserId();
        if (userId == 0) return Unauthorized();

        var (project, _) = await ResolveProjectByKeyAsync(projectKey);
        if (project == null) return NotFound();

        if (!await _permissionService.HasProjectPermissionAsync(userId, project.Id, ProjectRole.MEMBER))
            return Forbid();

        take = Math.Clamp(take, 1, 100);

        var events = await _context.ActivityEvents
            .Where(a => a.ProjectId == project.Id)
            .OrderByDescending(a => a.CreatedAt)
            .Take(take)
            .ToListAsync();

        return Ok(events);
    }

    [HttpPost("{id}/members")]
    public async Task<IActionResult> AddMember(int id, [FromBody] AddProjectMemberRequest request)
    {
        var currentUserId = GetCurrentUserId();
        
        // ADMIN or MANAGER can invite users
        var role = await _permissionService.GetUserRoleAsync(currentUserId, id);
        if (role == null || role == ProjectRole.MEMBER) return Forbid();

        // MANAGER can only invite MEMBERS
        if (role == ProjectRole.MANAGER && request.Role != ProjectRole.MEMBER)
            return Unauthorized("Managers can only invite Members.");

        var success = await _projectService.AddMemberAsync(id, request.UserId, request.Role);
        if (!success) return BadRequest("User is already a member or invalid request.");

        return Ok(new { success = true });
    }

    [HttpPost("by-key/{projectKey}/members")]
    public async Task<IActionResult> AddMemberByKey([FromRoute] string projectKey, [FromBody] AddProjectMemberRequest request)
    {
        var currentUserId = GetCurrentUserId();
        if (currentUserId == 0) return Unauthorized();

        var (project, _) = await ResolveProjectByKeyAsync(projectKey);
        if (project == null) return NotFound();

        var role = await _permissionService.GetUserRoleAsync(currentUserId, project.Id);
        if (role == null || role == ProjectRole.MEMBER) return Forbid();

        if (role == ProjectRole.MANAGER && request.Role != ProjectRole.MEMBER)
            return Unauthorized("Managers can only invite Members.");

        var success = await _projectService.AddMemberAsync(project.Id, request.UserId, request.Role);
        if (!success) return BadRequest("User is already a member or invalid request.");

        return Ok(new { success = true });
    }

    [HttpPut("{id}/members/{targetUserId}/role")]
    public async Task<IActionResult> UpdateMemberRole(int id, int targetUserId, [FromBody] UpdateProjectRoleRequest request)
    {
        var currentUserId = GetCurrentUserId();
        var myRole = await _permissionService.GetUserRoleAsync(currentUserId, id);

        if (myRole == null) return Forbid();

        // Only ADMIN can change roles generally
        if (myRole == ProjectRole.ADMIN)
        {
            // Transfer ADMIN if needed
            if (request.NewRole == ProjectRole.ADMIN)
            {
                // Assign new admin
                await _projectService.UpdateMemberRoleAsync(id, targetUserId, ProjectRole.ADMIN);
                // Step down to Manager
                await _projectService.UpdateMemberRoleAsync(id, currentUserId, ProjectRole.MANAGER);
                return Ok(new { message = "Admin rights transferred." });
            }
            await _projectService.UpdateMemberRoleAsync(id, targetUserId, request.NewRole);
        }
        else if (myRole == ProjectRole.MANAGER)
        {
            // Manager can only manage Members
            var targetRole = await _permissionService.GetUserRoleAsync(targetUserId, id);
            if (targetRole != ProjectRole.MEMBER || request.NewRole != ProjectRole.MEMBER)
                return Forbid();
            
            await _projectService.UpdateMemberRoleAsync(id, targetUserId, request.NewRole);
        }
        else return Forbid();

        return Ok(new { success = true });
    }

    [HttpPut("by-key/{projectKey}/members/{targetUserId}/role")]
    public async Task<IActionResult> UpdateMemberRoleByKey([FromRoute] string projectKey, int targetUserId, [FromBody] UpdateProjectRoleRequest request)
    {
        var currentUserId = GetCurrentUserId();
        if (currentUserId == 0) return Unauthorized();

        var (project, _) = await ResolveProjectByKeyAsync(projectKey);
        if (project == null) return NotFound();

        return await UpdateMemberRole(project.Id, targetUserId, request);
    }

    [HttpDelete("{id}/members/{targetUserId}")]
    public async Task<IActionResult> RemoveMember(int id, int targetUserId)
    {
        var currentUserId = GetCurrentUserId();
        var myRole = await _permissionService.GetUserRoleAsync(currentUserId, id);
        
        if (myRole == null) return Forbid();

        // Admin can remove anyone
        if (myRole == ProjectRole.ADMIN)
        {
            if (targetUserId == currentUserId)
            {
                if (await _permissionService.IsOnlyAdminAsync(currentUserId, id))
                    return BadRequest("Assign another admin before leaving.");
            }
            await _projectService.RemoveMemberAsync(id, targetUserId);
        }
        else if (myRole == ProjectRole.MANAGER)
        {
            var targetRole = await _permissionService.GetUserRoleAsync(targetUserId, id);
            if (targetRole != ProjectRole.MEMBER) return Forbid();
            await _projectService.RemoveMemberAsync(id, targetUserId);
        }
        else if (targetUserId == currentUserId) // Member leaving
        {
            await _projectService.RemoveMemberAsync(id, targetUserId);
        }
        else return Forbid();

        return Ok(new { success = true });
    }

    [HttpDelete("by-key/{projectKey}/members/{targetUserId}")]
    public async Task<IActionResult> RemoveMemberByKey([FromRoute] string projectKey, int targetUserId)
    {
        var currentUserId = GetCurrentUserId();
        if (currentUserId == 0) return Unauthorized();

        var (project, _) = await ResolveProjectByKeyAsync(projectKey);
        if (project == null) return NotFound();

        return await RemoveMember(project.Id, targetUserId);
    }

    [HttpDelete("by-key/{projectKey}")]
    public async Task<IActionResult> DeleteProjectByKey([FromRoute] string projectKey)
    {
        var userId = GetCurrentUserId();
        if (userId == 0) return Unauthorized();

        var (project, _) = await ResolveProjectByKeyAsync(projectKey);
        if (project == null) return NotFound();

        return await DeleteProject(project.Id);
    }

    

}