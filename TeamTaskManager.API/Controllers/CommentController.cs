using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TeamTaskManager.API.DTOs;
using TeamTaskManager.API.Entities;
using TeamTaskManager.API.Interfaces;

namespace TeamTaskManager.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class CommentController : ControllerBase
{
    private readonly ICommentService _commentService;
    private readonly ITaskService _taskService;
    private readonly IPermissionService _permissionService;

    public CommentController(ICommentService commentService, ITaskService taskService, IPermissionService permissionService)
    {
        _commentService = commentService;
        _taskService = taskService;
        _permissionService = permissionService;
    }

    private int GetCurrentUserId()
    {
        var claim = User.FindFirst(ClaimTypes.NameIdentifier) ?? User.FindFirst("sub");
        return claim != null ? int.Parse(claim.Value) : 0;
    }

    //1.Post: Belirli bir göreve yorum ekle
    //URL örneği : POST /api/Commment/task/1
    [HttpPost("task/{taskId}")]
    public async Task<IActionResult> AddComment([FromRoute] int taskId, [FromBody] AddCommentRequest request)
    {
        var userId = GetCurrentUserId();
        if (userId == 0) return Unauthorized();

        var task = await _taskService.GetTaskByIdAsync(taskId);
        if (task == null) return NotFound();

        // Any member can comment
        if (!await _permissionService.HasProjectPermissionAsync(userId, task.ProjectId, ProjectRole.MEMBER))
            return Forbid();

        var comment = await _commentService.AddCommentAsync(taskId, userId, request);
        return Ok(comment);
    }

     // 2. GET: Belirli bir görevin yorumlarını listele
    // URL örneği: GET /api/Comment/task/1
    [HttpGet("task/{taskId}")]
    public async Task<IActionResult> GetComments([FromRoute] int taskId)
    {
        var userId = GetCurrentUserId();
        var task = await _taskService.GetTaskByIdAsync(taskId);
        if (task == null) return NotFound();

        if (!await _permissionService.HasProjectPermissionAsync(userId, task.ProjectId, ProjectRole.MEMBER))
            return Forbid();

        var comments = await _commentService.GetCommentsByTaskIdAsync(taskId);
        return Ok(comments);
    }
}