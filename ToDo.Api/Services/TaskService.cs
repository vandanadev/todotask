using Microsoft.EntityFrameworkCore;
using ToDo.Api.Data;
using ToDo.Api.Models;

namespace ToDo.Api.Services
{
    public class TaskService
    {
        private readonly TaskRepository _repo;
        public TaskService(TaskRepository repo) => _repo = repo;

        public IQueryable<TodoTask> GetAllTasks() => _repo.GetAll();

        public async Task<TodoTask> CreateTask(string title, string? description)
        {
            var task = new TodoTask { Title = title, Description = description };
            return await _repo.AddAsync(task);
        }

        public async Task<TodoTask?> ToggleStatus(int id)
        {
            var task = await _repo.GetAll().FirstOrDefaultAsync(t => t.Id == id);
            if (task == null) return null;
            string newStatus = task.Status == "Pending" ? "Completed" : "Pending";
            return await _repo.UpdateStatusAsync(id, newStatus);
        }

        public async Task<TodoTask?> UpdateTask(int id, string title, string? description)
        {
            var task = await _repo.UpdateTaskAsync(id, title, description);
            return task;
        }
    }
}
