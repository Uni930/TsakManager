using TaskManager.Models;
using TaskManager.Repositories;
using TaskManager.Services;
using TaskStatusEnum = TaskManager.Models.TaskStatus;

namespace TaskManager.Services
{
    public class TaskService : ITaskService
    {
        private readonly ITaskRepository repository;
        private int nextId;

        public TaskService(ITaskRepository repository)
        {
            this.repository = repository;
            nextId = repository.GetAll().Any()
                ? repository.GetAll().Max(t => t.Id) + 1
                : 1;
        }

        public void AddTask(string title)
        {
            var task = new TaskItem(nextId++, title);
            repository.Add(task);
        }

        public void CompleteTask(int id)
        {
            var task = repository.GetAll().FirstOrDefault(t => t.Id == id);
            if (task != null)
            {
                task.Status = TaskStatusEnum.Done;
                repository.Update(task);
            }
        }

        public List<TaskItem> GetAllTasks()
        {
            return repository.GetAll();
        }
    }
}
