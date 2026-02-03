using System.Collections.Generic;
using TaskManager.Models;

namespace TaskManager.Services
{
    public interface ITaskService
    {
        void AddTask(string title);
        void CompleteTask(int id);
        List<TaskItem> GetAllTasks();
    }
}
