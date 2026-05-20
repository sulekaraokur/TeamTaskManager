using TeamTaskManager.API.DTOs;
using TeamTaskManager.API.Data;
using TeamTaskManager.API.Entities;
using TeamTaskManager.API.Interfaces;

namespace TeamTaskManager.API.Services;

public class CommentService : ICommentService
{
    private readonly ICommentRepository _commentRepository;
    private readonly ITaskRepository _taskRepository; //Görevin var olup olmadığını kontrol edecek

    private readonly INotificationService _notificationService;
    private readonly AppDbContext _context;

    public CommentService(ICommentRepository commentRepository, ITaskRepository taskRepository, INotificationService notificationService, AppDbContext context)
    {
        _commentRepository = commentRepository;
        _taskRepository = taskRepository;
        _notificationService = notificationService;
        _context = context;
    }

    public async Task<Comment?> AddCommentAsync(int taskId, int userId ,AddCommentRequest request)
    {
        //1.Kural : Önce böyle bir task var mı diye kontrol et
        var taskExists = await _taskRepository.GetTaskByIdAsync(taskId);
        if(taskExists == null)
        {
            return null; // olmayan göreve yorum yapılmaz
            //Garsona(controller) boş dön 404
        }

        //2.Yeni tabağı(entity) hazırla
        var newComment = new Comment
        {
            Content =request.Content,
            TaskItemId = taskId,
            UserId = userId
            //createdAt zaten otomatik olarak şu anki zamanı atayacak
        };

        //3.Aşçıya(repository) bunu kaydet de
        await _commentRepository.AddCommentAsync(newComment);

        _context.ActivityEvents.Add(new ActivityEvent
        {
            ProjectId = taskExists.ProjectId,
            TaskItemId = taskId,
            ActorUserId = userId,
            Type = "comment_added",
            Message = $"Comment added on: {taskExists.Title}",
            CreatedAt = TeamTaskManager.API.Helpers.DateTimeHelper.GetTurkeyTime()
        });
        await _context.SaveChangesAsync();

        // [Notification Trigger]
        if (taskExists.AssignedUserId.HasValue && taskExists.AssignedUserId.Value != userId)
        {
            await _notificationService.CreateNotificationAsync(
                taskExists.AssignedUserId.Value,
                "New Comment",
                $"New comment on your task: {taskExists.Title}",
                "alert"
            );
        }

        //4.Hazırlanan tabağı garsona(controller) gönder
        return newComment;

    }

    public async Task<IEnumerable<Comment>> GetCommentsByTaskIdAsync(int taskId)
    {
        //yorumları getirmek için ekstra bir kurala gerek yok,direkt 
        //repodan isteyip controllera veriyoruz
        return await _commentRepository.GetCommentsByTaskIdAsync(taskId);
    }

}
