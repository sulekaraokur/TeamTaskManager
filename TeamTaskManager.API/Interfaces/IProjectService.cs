using TeamTaskManager.API.Entities;

namespace TeamTaskManager.API.Interfaces;

public interface IProjectService
{
    // Tüm projeleri veya sadece kullanıcının üye olduğu projeleri listeleme kuralı
    Task<IEnumerable<Project>> GetAllAsync(int? userId = null);
    
    // Kullanıcıdan sadece projenin adını ve açıklamasını alacağız
    Task<Project> CreateProjectAsync(string name, string description, int userId);

    Task<Project?> GetBySlugAsync(string slug);

    Task DeleteProjectAsync(int id);

    // Üye Yönetimi
    Task<IEnumerable<ProjectMember>> GetMembersAsync(int projectId);
    Task<bool> AddMemberAsync(int projectId, int userId, ProjectRole role);
    Task<bool> UpdateMemberRoleAsync(int projectId, int userId, ProjectRole newRole);
    Task<bool> RemoveMemberAsync(int projectId, int userId);
}