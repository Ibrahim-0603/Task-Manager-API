using TaskManagerApi.Api.Repositories.Interfaces;
using TaskManagerApi.Api.Services.Interfaces;
using TaskManagerApi.Api.Exceptions;
using TaskManagerApi.Api.Models;
namespace TaskManagerApi.Api.Services;

public class TaskService : ITaskService
{
      private readonly ITaskRepository _taskRepository;
      public TaskService(ITaskRepository taskRepository)
      {
            _taskRepository = taskRepository;
      }

      public PagedResult<TaskItem> GetAllTasks(TaskFilterParams filterParams)
      {
            var _tasks = _taskRepository.GetAll().AsEnumerable();
            var query = _tasks.AsEnumerable();
            var allowedSort =
            new Dictionary<string, Func<TaskItem, object>>
            {
                  ["title"] = t => t.Title,
                  ["createdAt"] = t => t.CreatedAt,
                  ["isCompleted"] = t => t.IsCompleted
            };

            if (allowedSort.TryGetValue(
                  filterParams.SortBy ?? "createdAt", out var keySelector))
            {
                  query = filterParams.Order == "desc"
                        ? query.OrderByDescending(keySelector)
                        : query.OrderBy(keySelector);
            }
            if (!string.IsNullOrWhiteSpace(filterParams.Search))
            {
                  query = query.Where(t => t.Title.Contains(filterParams.Search, StringComparison.OrdinalIgnoreCase));
            }
            if (filterParams.IsCompleted.HasValue)
                  query = query.Where(t => t.IsCompleted == filterParams.IsCompleted.Value);

            var totalCount = query.Count();
            var data = query.Skip((filterParams.Page - 1) * filterParams.PageSize)
                            .Take(filterParams.PageSize)
                            .ToList();
            return new PagedResult<TaskItem>
            {
                  Data = data,
                  Page = filterParams.Page,
                  PageSize = filterParams.PageSize,
                  TotalCount = totalCount
            };
      }

      public TaskItem? GetTaskById(int id) => _taskRepository.GetById(id) ?? throw new NotFoundException($"Task with id {id} not found.");
      public TaskItem CreateTask(string title)
      {
            bool taskExists = _taskRepository.GetAll().Any(t => t.Title.Equals(title));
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
