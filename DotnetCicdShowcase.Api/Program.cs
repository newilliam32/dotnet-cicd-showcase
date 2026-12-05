using DotnetCicdShowcase.Api.Data;
using DotnetCicdShowcase.Api.Models;
using DotnetCicdShowcase.Api.Services;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Provedor condicional: SQL Server se houver connection string; senão InMemory.
var connectionString = builder.Configuration.GetConnectionString("Default");

if (!string.IsNullOrWhiteSpace(connectionString))
{
    builder.Services.AddDbContext<AppDbContext>(opt =>
        opt.UseSqlServer(connectionString));
}
else
{
    builder.Services.AddDbContext<AppDbContext>(opt =>
        opt.UseInMemoryDatabase("TarefasDb"));
}

builder.Services.AddOpenApi();

var app = builder.Build();

app.MapOpenApi();
app.MapScalarApiReference();

// Cria o schema na primeira execução (só tem efeito no SQL Server).
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

app.MapGet("/", () => "DotnetCicdShowcase API is running.");

app.MapGet("/api/tarefas", async (AppDbContext db) =>
    await db.Tarefas.ToListAsync());

app.MapGet("/api/tarefas/{id}", async (int id, AppDbContext db) =>
    await db.Tarefas.FindAsync(id) is Tarefa t
        ? Results.Ok(t)
        : Results.NotFound());

app.MapPost("/api/tarefas", async (Tarefa input, AppDbContext db) =>
{
    TarefaValidator.ValidarTitulo(input.Titulo);
    input.Id = 0;
    input.Concluida = false;
    input.DataCriacao = DateTime.UtcNow;
    db.Tarefas.Add(input);
    await db.SaveChangesAsync();
    return Results.Created($"/api/tarefas/{input.Id}", input);
});

app.MapPut("/api/tarefas/{id}/concluir", async (int id, AppDbContext db) =>
{
    var tarefa = await db.Tarefas.FindAsync(id);
    if (tarefa is null) return Results.NotFound();
    tarefa.Concluida = true;
    await db.SaveChangesAsync();
    return Results.Ok(tarefa);
});

app.MapDelete("/api/tarefas/{id}", async (int id, AppDbContext db) =>
{
    var tarefa = await db.Tarefas.FindAsync(id);
    if (tarefa is null) return Results.NotFound();
    db.Tarefas.Remove(tarefa);
    await db.SaveChangesAsync();
    return Results.NoContent();
});

app.Run();

public partial class Program { }