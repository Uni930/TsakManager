using System.Text.Json;
using TaskManager.Models;

namespace TaskManager.Repositories
{
    public class JsonTaskRepository : ITaskRepository
    {
        private const string FilePath = "tasks.json";
        private List<TaskItem> tasks;

        public JsonTaskRepository()
        {
            if (File.Exists(FilePath))
            {
                string json = File.ReadAllText(FilePath);
                tasks = JsonSerializer.Deserialize<List<TaskItem>>(json) ?? new();
            }
            else
            {
                tasks = new();
            }
        }

        public List<TaskItem> GetAll()
        {
            return tasks;
        }

        public void Add(TaskItem task)
        {
            tasks.Add(task);
            Save();
        }

        public void Update(TaskItem task)
        {
            Save();
        }

        public void Save()
        {
            string json = JsonSerializer.Serialize(tasks, new JsonSerializerOptions
            {
                WriteIndented = true
            });
            File.WriteAllText(FilePath, json);
        }
    }
}
