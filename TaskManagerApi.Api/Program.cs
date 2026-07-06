using TaskManagerApi.Api.Repositories;
using TaskManagerApi.Api.Services;
using TaskManagerApi.Api.Services.Interfaces;
using TaskManagerApi.Api.Repositories.Interfaces;
using TaskManagerApi.Api.Middleware;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllers();
builder.Services.AddScoped<ITaskRepository, TaskRepository>();
builder.Services.AddScoped<ITaskService, TaskService>();

builder.Services.AddOpenApi();
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
app.UseMiddleware<GlobalExceptionMiddleware>();
app.UseRouting();
app.UseAuthorization();
app.MapControllers();

app.Run();
