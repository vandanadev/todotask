using Microsoft.EntityFrameworkCore;
using ToDo.Api.Data;

namespace ToDo.Api.Infrastructure
{
    public static class DbInitializer
    {
        public static void Initialize(AppDbContext context)
        {
            context.Database.Migrate();
        }
    }
}
