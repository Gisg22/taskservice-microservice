using Microsoft.AspNetCore.Mvc;
using TaskService.Dtos;
using TaskService.Models;
using TaskService.Repositories;

namespace TaskService.Controllers;

[ApiController]
[Route("api/tasks")]
public class TasksController : ControllerBase
{
    private readonly ITaskRepository _taskRepository;

    public TasksController(ITaskRepository taskRepository)
    {
        _taskRepository = taskRepository;
    }

    [HttpGet]
    public ActionResult<IEnumerable<BaseTask>> GetAllTasks()
    {
        var tasks = _taskRepository.GetAll();
        return Ok(tasks);
    }

    [HttpPost("bug")]
    public ActionResult<BugReportTask> CreateBugReport([FromBody] CreateBugReportTaskDto dto)
    {
        var bugTask = new BugReportTask(dto.Title, dto.SeverityLevel);

        bugTask.OnTaskCompleted += task =>
        {
            Console.WriteLine($"Task completed: {task.Title}, Id: {task.Id}");
        };

        _taskRepository.Add(bugTask);

        return CreatedAtAction(nameof(GetAllTasks), new { id = bugTask.Id }, bugTask);
    }

    [HttpPut("{id}/complete")]
    public ActionResult CompleteTask(Guid id)
    {
        var task = _taskRepository.GetById(id);

        if (task is null)
        {
            return NotFound($"Task with id {id} was not found.");
        }

        task.CompleteTask();

        return Ok(task);
    }
}