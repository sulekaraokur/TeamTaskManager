using TeamTaskManager.API.Entities;
using TeamTaskManager.API.Interfaces;
using System.Text;
using System.Text.RegularExpressions;
using TeamTaskManager.API.Data;

namespace TeamTaskManager.API.Services;

public class ProjectService : IProjectService
{
    private readonly IProjectRepository _projectRepository;
    private readonly AppDbContext _context;

    //şefimiz,projelerle ilgilenen yamağı(repository)
    //yanına çağırıyor.
    public ProjectService(IProjectRepository projectRepository, AppDbContext context)
    {
        _projectRepository = projectRepository;
        _context = context;
    }

    public async Task<IEnumerable<Project>> GetAllAsync(int? userId = null)
    {
        return await _projectRepository.GetAllProjectsAsync(userId);
    }

    public Task<Project?> GetBySlugAsync(string slug)
    {
        return _projectRepository.GetProjectBySlugAsync(slug);
    }

    public async Task<Project> CreateProjectAsync(string name, string description, int userId)
    {
        if(string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Proje adı boş bırakılamaz!");
        }

        var publicId = Guid.NewGuid();
        var baseSlug = Slugify(name);
        var slug = await EnsureUniqueSlugAsync(baseSlug, publicId);

        var newProject = new Project
        {
            PublicId = publicId,
            Slug = slug,
            Name = name,
            Description = description,
            CreatedAt = TeamTaskManager.API.Helpers.DateTimeHelper.GetTurkeyTime()
        };

        var project = await _projectRepository.AddProjectAsync(newProject);

        // Automatically assign the creator as ADMIN
        await _projectRepository.AddMemberAsync(new ProjectMember
        {
            ProjectId = project.Id,
            UserId = userId,
            Role = ProjectRole.ADMIN
        });

        _context.ActivityEvents.Add(new ActivityEvent
        {
            ProjectId = project.Id,
            ActorUserId = userId,
            Type = "project_created",
            Message = $"Project created: {project.Name}",
            CreatedAt = TeamTaskManager.API.Helpers.DateTimeHelper.GetTurkeyTime()
        });
        await _context.SaveChangesAsync();

        return project;
    }   

    private async Task<string> EnsureUniqueSlugAsync(string baseSlug, Guid publicId)
    {
        var slug = string.IsNullOrWhiteSpace(baseSlug) ? "project" : baseSlug;
        if (!await _projectRepository.SlugExistsAsync(slug))
            return slug;

        // Stable suffix derived from PublicId to avoid repeated collisions.
        var suffix = ShortStableSuffix(publicId, length: 6);
        var candidate = $"{slug}-{suffix}";
        if (!await _projectRepository.SlugExistsAsync(candidate))
            return candidate;

        // Extremely unlikely, but keep trying with a counter.
        for (var i = 2; i < 1000; i++)
        {
            candidate = $"{slug}-{suffix}-{i}";
            if (!await _projectRepository.SlugExistsAsync(candidate))
                return candidate;
        }

        throw new InvalidOperationException("Unable to generate a unique project slug.");
    }

    private static string Slugify(string input)
    {
        var s = input.Trim().ToLowerInvariant();
        s = Regex.Replace(s, @"[^a-z0-9]+", "-");
        s = Regex.Replace(s, @"-+", "-");
        s = s.Trim('-');
        return s;
    }

    private static string ShortStableSuffix(Guid publicId, int length)
    {
        // Use a base32-ish alphabet from GUID bytes (no confusing chars).
        const string alphabet = "23456789abcdefghjkmnpqrstuvwxyz0"; // 32 chars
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
                var idx = (int)((acc >> bits) & 31);
                sb.Append(alphabet[idx]);
            }
            if (sb.Length >= length) break;
        }

        while (sb.Length < length) sb.Append('x');
        return sb.ToString();
    }

    public async Task<IEnumerable<ProjectMember>> GetMembersAsync(int projectId)
    {
        return await _projectRepository.GetProjectMembersAsync(projectId);
    }

    public async Task<bool> AddMemberAsync(int projectId, int userId, ProjectRole role)
    {
        var existing = await _projectRepository.GetProjectMemberAsync(projectId, userId);
        if (existing != null) return false;

        await _projectRepository.AddMemberAsync(new ProjectMember
        {
            ProjectId = projectId,
            UserId = userId,
            Role = role
        });
        return true;
    }

    public async Task<bool> UpdateMemberRoleAsync(int projectId, int userId, ProjectRole newRole)
    {
        var member = await _projectRepository.GetProjectMemberAsync(projectId, userId);
        if (member == null) return false;

        member.Role = newRole;
        await _projectRepository.UpdateMemberAsync(member);
        return true;
    }

    public async Task<bool> RemoveMemberAsync(int projectId, int userId)
    {
        var member = await _projectRepository.GetProjectMemberAsync(projectId, userId);
        if (member == null) return false;

        await _projectRepository.RemoveMemberAsync(member);
        return true;
    }


public async Task DeleteProjectAsync(int id)
{
    await _projectRepository.DeleteProjectAsync(id);
}
    

    
}

//dikkat edersen şef(service) projenin adının boş olup olmadığını
//kontrol etti ve oluşturulma tarihini otomatik adadı.
//Yamak(repository) bunları düşünmezdi. İşte görev ayrımı budur


//sırada merkeze(program.cs) yeni ekibi tanıtmalıyız.

