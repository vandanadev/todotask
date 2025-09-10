using ToDo.Api.Models;
using ToDo.Api.Services;

namespace ToDo.Api.GraphQL
{
    public class TaskMutation
    {
        public async Task<TodoTask> CreateTask(string Title, string? Description, [Service] TaskService service)
        {
            if (string.IsNullOrWhiteSpace(Title))
                throw new GraphQLException("Title is required");

            return await service.CreateTask(Title, Description);
        }

        public async Task<TodoTask?> ToggleStatus(int id, [Service] TaskService service)
        {
            return await service.ToggleStatus(id);
        }

        public async Task<TodoTask?> UpdateTask(int id, string title, string? description, [Service] TaskService service)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new GraphQLException("Title is required");

            return await service.UpdateTask(id, title, description);
        }
    }
}
