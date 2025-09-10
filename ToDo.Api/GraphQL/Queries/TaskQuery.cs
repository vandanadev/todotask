using ToDo.Api.Models;
using ToDo.Api.Services;

namespace ToDo.Api.GraphQL.Queries
{
    public class TaskQuery
    {
        public IQueryable<TodoTask> GetAllTasks([Service] TaskService service)
        {
            return service.GetAllTasks();
        }
    }
}
