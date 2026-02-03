using TaskManager.Models;

namespace TaskManager.Repositories
{
    public interface ITaskRepository
    {
        List<TaskItem> GetAll();
        void Add(TaskItem task);
        void Update(TaskItem task);
        void Save();
    }
}
