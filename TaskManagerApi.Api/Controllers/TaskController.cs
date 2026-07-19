using Microsoft.AspNetCore.Mvc;
using TaskManagerApi.Api.Services.Interfaces;
using TaskManagerApi.Api.Models;
namespace TaskManagerApi.Api.Controllers;

[ApiController]
[Route("api/[controller]")]

public class TaskController : ControllerBase
{
      private readonly ITaskService _taskService;
      public TaskController(ITaskService taskService)
      {
            _taskService = taskService;
      }

      // GET/api/tasks
      /// <summary>
      /// Returns all tasks from repository
      /// </summary>
      /// <param name="filterParams">Task filter query</param>
      /// <response code = "200">Tasks found and returned</response>
      [HttpGet]
      [ProducesResponseType(typeof(IEnumerable<TaskItem>), StatusCodes.Status200OK)]
      public IActionResult GetAll([FromQuery] TaskFilterParams filterParams)
      {
            var result = _taskService.GetAllTasks(filterParams);
            return Ok(result);
      }

      // GET/api/tasks/{id}
      /// <summary>
      /// Gets task by ID
      /// </summary>
      /// <param name="id">Task ID</param>
      /// <response code = "200">Task found and returned</response>
      /// <response code = "404">Task not found</response>
      [HttpGet("{id}")]
      [ProducesResponseType(typeof(IEnumerable<TaskItem>), StatusCodes.Status200OK)]
      [ProducesResponseType(typeof(IEnumerable<TaskItem>), StatusCodes.Status404NotFound)]

      public IActionResult GetById(int id)
      {
            var task = _taskService.GetTaskById(id);
            if (task is null) return NotFound();
            return Ok(task);
      }

      // POST/api/tasks
      /// <summary>
      /// Create new task
      /// </summary>
      /// <param name="task">Task item</param>
      /// <response code = "201">Task created successfully</response>
      [HttpPost]
      [ProducesResponseType(typeof(IEnumerable<TaskItem>), StatusCodes.Status201Created)]

      public IActionResult Create([FromBody] TaskItem task)
      {
            var created = _taskService.CreateTask(task.Title);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
      }
}