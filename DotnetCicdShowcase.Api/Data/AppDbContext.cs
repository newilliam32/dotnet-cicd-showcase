using DotnetCicdShowcase.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace DotnetCicdShowcase.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Tarefa> Tarefas => Set<Tarefa>();
}