using System.Runtime.CompilerServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TeamTaskManager.API.DTOs;
using TeamTaskManager.API.Entities;
using TeamTaskManager.API.Interfaces;

namespace TeamTaskManager.API.Controllers;

[Authorize] //Güvenlik kalkanı, sadece giriş yapmış(tokenı olan)
//kişiler görev ekleyebilir ya da görebilir.
[ApiController]
[Route("api/[controller]")]

public class TaskController : ControllerBase
{
    private readonly ITaskService _taskService;
    private readonly IPermissionService _permissionService;

    public TaskController(ITaskService taskService, IPermissionService permissionService)
    {
        _taskService = taskService;
        _permissionService = permissionService;
    }

    private int GetCurrentUserId()
    {
        var claim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier) ?? User.FindFirst("sub");
        return claim != null ? int.Parse(claim.Value) : 0;
    }

    /// <summary>
    /// Sisteme yeni bir görev ekler
    /// </summary>
    /// <param name="request">//eklenecek görevin başlık ve proje ID bilgileri</param>
    /// <returns>Oluşturulan görevin detayları</returns>
    ///<response code="200">Görev başarıyla oluşturulduğunda döner</response>
    /// <response code="400">Gönderilen veriler eksik veya hatalıysa (Validasyon hatası) döner</response>

    //1.POST: Yeni görev ekleme
    [HttpPost]
    public async Task<IActionResult> CreateTask([FromBody] CreateTaskRequest request)
    {
        var userId = GetCurrentUserId();
        if (!await _permissionService.HasProjectPermissionAsync(userId, request.ProjectId, ProjectRole.MEMBER))
            return Forbid();

        var newTask = await _taskService.CreateTaskAsync(request);
        return Ok(newTask);
    }

    //2.GET: Belirli bir projenin görevlerini listeleme
    //URL örneği : GET /api/Task/project/5 (5 numaralı projenin görevleri)

    [HttpGet("project/{projectId}")]
    public async Task<IActionResult> GetTasksByProjectId([FromRoute] int projectId, [FromQuery] PaginationFilter filter)
    {
        var userId = GetCurrentUserId();
        if (!await _permissionService.HasProjectPermissionAsync(userId, projectId, ProjectRole.MEMBER))
            return Forbid();

        var tasks = await _taskService.GetTasksByProjectIdAsync(projectId,filter);
        return Ok(tasks);
    }

    //3.PUT : Mevcut Bir Görevi Güncelleme
    //URL örneği: PUT/api/Task/5 (5 numaralı görevi günceller)
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateTask([FromRoute] int id, [FromBody] UpdateTaskRequest request)
    {
        var userId = GetCurrentUserId();
        var task = await _taskService.GetTaskByIdAsync(id);
        if (task == null) return NotFound();

        var myRole = await _permissionService.GetUserRoleAsync(userId, task.ProjectId);
        if (myRole == null) return Forbid();

        // MEMBER can only edit their own tasks
        if (myRole == ProjectRole.MEMBER && task.AssignedUserId != userId)
            return Forbid("Members can only update tasks assigned to them.");

        var updatedTask = await _taskService.UpdateTaskAsync(id,request);
        return Ok(updatedTask); 
    }

    //güncellemek için put komutu kullanılır.{id} ise dinamik bir değişkendir.
    
    //[FromRoute] ind id: c# a diyoruz ki : gerekli olan bu id bilgisini
    //müşterinin girdiği url adresinden çekip al

    //[FromBody] UpdateTaskRequest request:c# a diyoruz ki güncellenecek
    //yeni başlık, açıklama ve IsCompleted gibi bilgileri ise Urlden değil
    //paketin gövdesinden (JSON dosyasından)al

    //4.Delete :Mevcut bir görevi silme
    //URL örneği: DELETE /api/Task/1 (1 numaralı görevi siler)
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTask([FromRoute] int id)
    {
        var userId = GetCurrentUserId();
        var task = await _taskService.GetTaskByIdAsync(id);
        if (task == null) return NotFound();

        // Only ADMIN and MANAGER can delete tasks
        if (!await _permissionService.HasProjectPermissionAsync(userId, task.ProjectId, ProjectRole.MANAGER))
            return Forbid();

        var isDeleted = await _taskService.DeleteTaskAsync(id);
        return NoContent();  
    }
    //5.PUT : Bir Göreve Kullanıcı Atama
    //URL örneği : PUT /api/Task/1/assign (1 numaralı göreve kullanıcı atar)
    [HttpPut("{id}/assign")]
    public async Task<IActionResult> AssignTask([FromRoute] int id, [FromBody] AssignTaskRequest request)
    {
        var userId = GetCurrentUserId();
        var task = await _taskService.GetTaskByIdAsync(id);
        if (task == null) return NotFound();

        // Only ADMIN and MANAGER can assign tasks
        if (!await _permissionService.HasProjectPermissionAsync(userId, task.ProjectId, ProjectRole.MANAGER))
            return Forbid();

        var assignedTask = await _taskService.AssignTaskAsync(id,request);
        return Ok(assignedTask);
    }
    
    //6. GET: Bana atanan görevleri getir
    [HttpGet("my-tasks")]
    public async Task<IActionResult> GetMyTasks()
    {
        var userId = GetCurrentUserId();
        if (userId == 0) return Unauthorized();

        var tasks = await _taskService.GetTasksByUserIdAsync(userId);
        
        var response = tasks.Select(t => new TaskItemDto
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
        }).ToList();

        return Ok(response);
    }
}

//IActionResult 404,204,200 döndürür bu Microsoft.AspNetCore.Mvc kütüph
//den gelir.