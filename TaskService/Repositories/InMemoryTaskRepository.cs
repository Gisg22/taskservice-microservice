using TaskService.Models;

namespace TaskService.Repositories;

public class InMemoryTaskRepository : ITaskRepository
{
    private readonly List<BaseTask> _tasks = new();

    public IEnumerable<BaseTask> GetAll()
    {
        return _tasks;
    }

    public BaseTask? GetById(Guid id)
    {
        return _tasks.FirstOrDefault(task => task.Id == id);
    }

    public void Add(BaseTask task)
    {
        _tasks.Add(task);
    }
}