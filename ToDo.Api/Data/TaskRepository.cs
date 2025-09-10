using Microsoft.EntityFrameworkCore;
using ToDo.Api.Models;

namespace ToDo.Api.Data
{
    public class TaskRepository
    {
        private readonly AppDbContext _db;
        public TaskRepository(AppDbContext db) => _db = db;

        public IQueryable<TodoTask> GetAll() => _db.Tasks.AsNoTracking();

        public async Task<TodoTask> AddAsync(TodoTask task)
        {
            _db.Tasks.Add(task);
            await _db.SaveChangesAsync();
            return task;
        }

        public async Task<TodoTask?> UpdateStatusAsync(int id, string status)
        {
            var t = await _db.Tasks.FindAsync(id);
            if (t == null) return null;
            t.Status = status;
            await _db.SaveChangesAsync();
            return t;
        }

        public async Task<TodoTask?> UpdateTaskAsync(int id, string title, string? description)
        {
            var t = await _db.Tasks.FindAsync(id);
            if (t == null) return null;

            t.Title = title;
            t.Description = description;

            await _db.SaveChangesAsync();
            return t;
        }
    }
}
