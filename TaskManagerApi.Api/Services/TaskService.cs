using TaskManagerApi.Api.Repositories.Interfaces;
using TaskManagerApi.Api.Services.Interfaces;
using TaskManagerApi.Api.Exceptions;
namespace TaskManagerApi.Api.Services;

public class TaskService : ITaskService
{
      private readonly ITaskRepository _taskRepository;
      public TaskService(ITaskRepository taskRepository)
      {
            _taskRepository = taskRepository;
      }
      public List<TaskItem> GetAllTasks() => _taskRepository.GetAll();
      public TaskItem? GetTaskById(int id) => _taskRepository.GetById(id) ?? throw new NotFoundException($"Task with id {id} not found.");
      public TaskItem CreateTask(string title)
      {
            bool taskExists = _taskRepository.GetAll().Any(t=>t.Title.Equals(title));
            if (taskExists)
                  throw new ConflictException($"Task with title '{title}' already exists.");

            var task = new TaskItem
            {

                  Title = title,
                  IsCompleted = false,
                  CreatedAt = DateTime.UtcNow
            };

            return _taskRepository.Add(task);
      }

}
