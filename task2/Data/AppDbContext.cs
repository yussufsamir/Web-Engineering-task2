using Microsoft.EntityFrameworkCore;
using task2.Models;

namespace task2.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}

    public DbSet<Member> Members => Set<Member>();
    public DbSet<Workout> Workouts => Set<Workout>();
}