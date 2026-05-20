using AutoMapper;
using Microsoft.EntityFrameworkCore;
using TeamTaskManager.API.DTOs;
using TeamTaskManager.API.Data;
using TeamTaskManager.API.Entities;
using TeamTaskManager.API.Interfaces;

namespace TeamTaskManager.API.Services;

public class TaskService : ITaskService
{
    private readonly ITaskRepository _taskRepository;

    private readonly IMapper _mapper; // Fotokopi makinemiz
    
    //Şef, veritabanı işlemlerini kendisi yapmaz
    //Mutfaktaki aşçıyı(repository) yanına çağırır

    private readonly INotificationService _notificationService;
    
    private readonly AppDbContext _context;

    public TaskService(ITaskRepository taskRepository, IMapper mapper, INotificationService notificationService, AppDbContext context)
    {
        _taskRepository = taskRepository;
        _mapper = mapper;
        _notificationService = notificationService;
        _context = context;
    }

    public async Task<IEnumerable<TaskItem>> GetTasksByProjectIdAsync(int projectId, PaginationFilter filter)
    {
        //Şef, "Bana bu projenin görevlerini getir" diyerek
        //işi doğrudan aşçıya(repository) paslıyor.
       return await _taskRepository.GetTaskByProjectIdAsync(projectId, filter);
    
    }
    public async Task<TaskItem?> GetTaskByIdAsync(int id)
    {
        return await _taskRepository.GetTaskByIdAsync(id);
    }

    public async Task<IEnumerable<TaskItem>> GetTasksByUserIdAsync(int userId)
    {
        return await _taskRepository.GetTasksByUserIdAsync(userId);
    }

    public async Task<TaskItem> CreateTaskAsync(CreateTaskRequest request)
    {
      //eski uzun kodlar yerine:
     //DTO içinden request al , otomatik olarak bir göreve(TaskITem) dönüştür
     var newTask = _mapper.Map<TaskItem>(request);

     //Tarih gibi DTO'da olmayan,bizim belirlediğimiz otomatik alanları
     //elle ekleyebiliriz.
        newTask.CreatedAt = TeamTaskManager.API.Helpers.DateTimeHelper.GetTurkeyTime();

        var created = await _taskRepository.AddTaskAsync(newTask);//Aşçıya(repository) "Bunu fırına ver ve kaydet" de

        _context.ActivityEvents.Add(new ActivityEvent
        {
            ProjectId = created.ProjectId,
            TaskItemId = created.Id,
            ActorUserId = null,
            Type = "task_created",
            Message = $"Task created: {created.Title}",
            CreatedAt = TeamTaskManager.API.Helpers.DateTimeHelper.GetTurkeyTime()
        });
        await _context.SaveChangesAsync();

        return created;
       
        
    }

    public async Task<TaskItem?> UpdateTaskAsync(int id , UpdateTaskRequest request)
    {
        //1.Aşama tabağı yani taskı bul
        var existingTask = await _taskRepository.GetTaskByIdAsync(id);

        //2.Aşama:Kontrol et (Business Logic)
        if(existingTask == null)
        {
            return null;
            //Task yoksa boş dön
        }

        bool assigneeChanged = existingTask.AssignedUserId != request.AssignedUserId;
        
        //3.Aşama: Updating or mapping
        existingTask.Title=request.Title;
        existingTask.Description=request.Description;
        existingTask.Status=request.Status;
        existingTask.Priority=request.Priority;
        existingTask.DueDate=request.DueDate;
        existingTask.AssignedUserId=request.AssignedUserId;
        
        //4.Aşama: Aşçıya(Repository) "Bunu fırına ver ve kaydet " de
        await _taskRepository.UpdateTaskAsync(existingTask);
        //Bilgileri verileri güncelledik ama bu değişiklik henüz sadece bilg.
        //geçici hafızasında RAM de duruyor. bu komutla aşçıya(repos.) aşçıya Değişik.ç
        //veritabanına kalıcı olarak yaz talimatını veriyoruz(SaveChangesAsync)



        _context.ActivityEvents.Add(new ActivityEvent
        {
            ProjectId = existingTask.ProjectId,
            TaskItemId = existingTask.Id,
            ActorUserId = null,
            Type = "task_updated",
            Message = $"Task updated: {existingTask.Title}",
            CreatedAt = TeamTaskManager.API.Helpers.DateTimeHelper.GetTurkeyTime()
        });
        await _context.SaveChangesAsync();

        if (assigneeChanged && request.AssignedUserId.HasValue)
        {
            await _notificationService.CreateNotificationAsync(
                request.AssignedUserId.Value,
                "New Task Assigned",
                $"You've been assigned to: {existingTask.Title}",
                "task"
            );
        }

        //5.Aşama: Son halini garsona(Controller) geri dönder
        return existingTask;

    }

    public async Task<bool> DeleteTaskAsync(int id)
    {
        //1.Taskı veritabanında bul
        var existingTask =  await _taskRepository.GetTaskByIdAsync(id);

        //2. Task yoksa(zaten silinmişse ya da hiç var olmamışsa )
        //false dön
        if(existingTask == null)
        {
            return false;
        }    

        //3.Task bulunduysa aşçıya(repository) bunu "sil" de
        await _taskRepository.DeleteTaskAsync(existingTask);

        //4.İşlem başarılı oldu mesajını controllera ilet
        return true;
    }


    public async Task<TaskItem?> AssignTaskAsync(int taskId, AssignTaskRequest request)
    {
        //1.Görevi bul
        var existingTask = await _taskRepository.GetTaskByIdAsync(taskId);

        //2.Görev yoksa null dön (Controller 404 dönecek)
        if(existingTask == null)
        {
            return null;
        }


        //3.Task üzerindeki "atanan kişi" etiketini yeni kullanıcı id si ile değiştir
        existingTask.AssignedUserId = request.UserId;

        //4.Aşcıya(repository) "bunu fırına ver ve kaydet " de
        await _taskRepository.UpdateTaskAsync(existingTask);

        _context.ActivityEvents.Add(new ActivityEvent
        {
            ProjectId = existingTask.ProjectId,
            TaskItemId = existingTask.Id,
            ActorUserId = null,
            Type = "task_assigned",
            Message = $"Task assigned: {existingTask.Title}",
            CreatedAt = TeamTaskManager.API.Helpers.DateTimeHelper.GetTurkeyTime()
        });
        await _context.SaveChangesAsync();

        // [Notification Trigger]
        if (request.UserId > 0)
        {
            await _notificationService.CreateNotificationAsync(
                request.UserId, 
                "New Task Assigned", 
                $"You've been assigned to: {existingTask.Title}", 
                "task"
            );
        }

        //5.Güncellenmiş taskı controllere(garson) gönder
        return existingTask;
    }
 
}
