using Microsoft.EntityFrameworkCore;
using ToDo.Api.Data;
using ToDo.Api.GraphQL;
using ToDo.Api.GraphQL.Queries;
using ToDo.Api.Infrastructure;
using ToDo.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactDevServer", policy =>
    {
        policy.WithOrigins("http://localhost:3000")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=tasks.db"));

builder.Services.AddScoped<TaskRepository>();
builder.Services.AddScoped<TaskService>();

// GraphQL
builder.Services
    .AddGraphQLServer()
    .AddQueryType<TaskQuery>()
    .AddMutationType<TaskMutation>()
    .AddFiltering()
    .AddSorting()
    .AddProjections();

var app = builder.Build();

app.UseCors("AllowReactDevServer");
app.UseDefaultFiles();
app.UseStaticFiles();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    DbInitializer.Initialize(db);
}

app.MapGraphQL();
app.Run();