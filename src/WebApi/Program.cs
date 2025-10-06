using Application;
using Domain;
using Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddSignalR();
builder.Services.AddCors(o => o.AddDefaultPolicy(p => p
    .AllowAnyOrigin()
    .AllowAnyHeader()
    .AllowAnyMethod()));

builder.Services.AddSingleton<ISensorRepository, SensorRepository>();
builder.Services.AddScoped<ISensorService, SensorService>();
builder.Services.AddHostedService<SensorSimulator>();

var app = builder.Build();

app.UseCors();
app.MapControllers();
app.MapHub<SensorHub>("/hub");

Console.WriteLine("API: http://localhost:5000");
app.Run();