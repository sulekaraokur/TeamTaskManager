using Microsoft.EntityFrameworkCore;
using TeamTaskManager.API.Data;
using TeamTaskManager.API.Entities;
using TeamTaskManager.API.Interfaces;

namespace TeamTaskManager.API.Repositories;

public class ProjectRepository : IProjectRepository
{
    private readonly AppDbContext _context;

    //yamağımıza mutfağın(veritabanının) anahtarını veriyoruz
    public ProjectRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Project>> GetAllProjectsAsync(int? userId = null)
    {
        IQueryable<Project> query = _context.Projects.Include(p => p.Tasks);
    
        if (userId.HasValue && userId.Value != 0)
        {
            // Filter projects where the user is a member
            query = query.Where(p => _context.ProjectMembers
                .Any(pm => pm.ProjectId == p.Id && pm.UserId == userId.Value));
        }
    
        return await query.ToListAsync();
    }

    public async Task<Project?> GetProjectByIdAsync(int id)
    {
        return await _context.Projects.Include(p => p.Tasks).FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task AddMemberAsync(ProjectMember member)
    {
        await _context.ProjectMembers.AddAsync(member);
        await _context.SaveChangesAsync();
    }

    public async Task<IEnumerable<ProjectMember>> GetProjectMembersAsync(int projectId)
    {
        return await _context.ProjectMembers
            .Include(pm => pm.User)
            .Where(pm => pm.ProjectId == projectId)
            .ToListAsync();
    }

    public async Task<ProjectMember?> GetProjectMemberAsync(int projectId, int userId)
    {
        return await _context.ProjectMembers
            .FirstOrDefaultAsync(pm => pm.ProjectId == projectId && pm.UserId == userId);
    }

    public Task<bool> SlugExistsAsync(string slug)
    {
        return _context.Projects.AnyAsync(p => p.Slug == slug);
    }

    public Task<Project?> GetProjectBySlugAsync(string slug)
    {
        return _context.Projects
            .Include(p => p.Tasks)
            .FirstOrDefaultAsync(p => p.Slug == slug);
    }

    public async Task UpdateMemberAsync(ProjectMember member)
    {
        _context.ProjectMembers.Update(member);
        await _context.SaveChangesAsync();
    }

    public async Task RemoveMemberAsync(ProjectMember member)
    {
        _context.ProjectMembers.Remove(member);
        await _context.SaveChangesAsync();
    }

    public async Task<Project> AddProjectAsync(Project project)
    {
        //Yeni bir proje eklemek için, projeyi Projects rafına koy ve kaydet
        _context.Projects.Add(project);
        await _context.SaveChangesAsync();
        return project; //Eklenen projeyi geri döndür
    }

    public async Task DeleteProjectAsync(int id)
{
    var project = await _context.Projects.FindAsync(id);
    if (project != null)
    {
        _context.Projects.Remove(project);
        await _context.SaveChangesAsync();
    }
}

}

//veritabanı kodları(entity framework) sadece bu dosyanın içinde
//kalsın istiyoruz.Diğer katmanlar verilerin nasıl
//kaydedildiğini bilmek zorunda kalmasın.
