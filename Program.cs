
using TaskManager.Repositories;

var builder = WebApplication.CreateBuilder(args);


var app = builder.Build();

builder.Services.AddScoped<ITaskRepository, TaskRepository>();

app.Run();