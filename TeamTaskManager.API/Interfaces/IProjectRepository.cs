using TeamTaskManager.API.Entities;

namespace TeamTaskManager.API.Interfaces;

public interface IProjectRepository
{
    // Tüm projeleri veya sadece kullanıcının üye olduğu projeleri listeleme kuralı
    Task<IEnumerable<Project>> GetAllProjectsAsync(int? userId = null);
    
    // Projeyi veya görevi getirme
    Task<Project?> GetProjectByIdAsync(int id);
    
    // Üye işlemleri
    Task AddMemberAsync(ProjectMember member);
    Task<IEnumerable<ProjectMember>> GetProjectMembersAsync(int projectId);
    Task<ProjectMember?> GetProjectMemberAsync(int projectId, int userId);
    Task UpdateMemberAsync(ProjectMember member);
    Task RemoveMemberAsync(ProjectMember member);

    Task<bool> SlugExistsAsync(string slug);
    Task<Project?> GetProjectBySlugAsync(string slug);
    Task<Project> AddProjectAsync(Project project);
    Task DeleteProjectAsync(int id);
}

//işçimizin(repository) hangi yeteneklere sahip olması gerektiğini
//belirliyoruz. şimdilik sadece hepsini getir ve yeni ekle
//komutlarını verdik.

