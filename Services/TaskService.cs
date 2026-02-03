using TaskManager.Models;

namespace TaskManager.Services
{
    public class TaskService : ITaskService
    {
        private List<TaskItem> tasks = new();
        private int nextId = 1;

        public void AddTask(string title)
        {
            tasks.Add(new TaskItem(nextId++, title));
        }

        public void CompleteTask(int id)
        {
            TaskItem? task = tasks.FirstOrDefault(t => t.Id == id);
            if (task != null)
            {
                task.IsDone = true;
            }
        }

        public List<TaskItem> GetAllTasks()
        {
            return tasks;
        }
    }
}