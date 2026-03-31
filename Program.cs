using System.Text.Json;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

// Добавляем поддержку Swagger для тестирования (как указано в требованиях)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Включаем Swagger UI
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

const string filePath = "Data/tasks.json";

// Вспомогательные методы для работы с JSON
List<TaskModel> LoadTasks()
{
    if (!File.Exists(filePath)) return new List<TaskModel>();
    var json = File.ReadAllText(filePath);
    return JsonSerializer.Deserialize<List<TaskModel>>(json) ?? new List<TaskModel>();
}

void SaveTasks(List<TaskModel> tasks)
{
    var json = JsonSerializer.Serialize(tasks, new JsonSerializerOptions { WriteIndented = true });
    File.WriteAllText(filePath, json);
}

// --- Эндпоинты API ---

// 1. Получить список всех задач
app.MapGet("/api/tasks", () => 
{
    var tasks = LoadTasks();
    return Results.Ok(tasks);
});

// 2. Получить задачу по ID
app.MapGet("/api/tasks/{id:int}", (int id) =>
{
    var tasks = LoadTasks();
    var task = tasks.FirstOrDefault(t => t.Id == id);
    return task is not null ? Results.Ok(task) : Results.NotFound();
});

// 3. Создать новую задачу
app.MapPost("/api/tasks", (TaskModel newTask) =>
{
    var tasks = LoadTasks();
    
    // Автоматическая генерация ID
    newTask.Id = tasks.Count > 0 ? tasks.Max(t => t.Id) + 1 : 1;
    newTask.IsCompleted = false; // По умолчанию новая задача не выполнена
    
    tasks.Add(newTask);
    SaveTasks(tasks);
    
    return Results.Created($"/api/tasks/{newTask.Id}", newTask);
});

// 4. Обновить задачу
app.MapPut("/api/tasks/{id:int}", (int id, TaskModel updatedTask) =>
{
    var tasks = LoadTasks();
    var index = tasks.FindIndex(t => t.Id == id);
    
    if (index == -1) return Results.NotFound();

    // Обновляем поля
    tasks[index].Title = updatedTask.Title;
    tasks[index].Description = updatedTask.Description;
    tasks[index].IsCompleted = updatedTask.IsCompleted;
    
    SaveTasks(tasks);
    return Results.NoContent();
});

// 5. Удалить задачу
app.MapDelete("/api/tasks/{id:int}", (int id) =>
{
    var tasks = LoadTasks();
    var taskToRemove = tasks.FirstOrDefault(t => t.Id == id);
    
    if (taskToRemove is null) return Results.NotFound();
    
    tasks.Remove(taskToRemove);
    SaveTasks(tasks);
    
    return Results.NoContent();
});

// Дополнительное задание: Получить только выполненные задачи
app.MapGet("/api/tasks/completed", () =>
{
    var tasks = LoadTasks();
    var completedTasks = tasks.Where(t => t.IsCompleted).ToList();
    return Results.Ok(completedTasks);
});

app.Run();

// Модель данных
public class TaskModel
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool IsCompleted { get; set; }
}