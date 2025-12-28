using SmartNotes.Application;
using SmartNotes.Domain.Interfaces;
using SmartNotes.Infrastructure.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Регистрация MVC
builder.Services.AddControllers();

// Регистрация слоёв
builder.Services.AddInfrastructure();
builder.Services.AddSingleton<INotesService, NotesService>();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Middleware
app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();
