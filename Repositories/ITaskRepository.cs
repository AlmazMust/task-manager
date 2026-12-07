using TaskManager.Models;

namespace TaskManager.Repositories
{
    public interface ITaskRepository
    {
        IEnumerable<TaskItem> GetAll(string? status = null, string? priority = null, string? search = null);
        TaskItem? GetById(int id);
        TaskItem Add(TaskInput input);
        bool Update(int id, TaskInput input);
        bool Delete(int id);
    }
}