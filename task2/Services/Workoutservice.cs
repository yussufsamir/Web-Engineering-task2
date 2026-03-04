using task2.Interfaces;
using task2.Models;
using task2.Data;

namespace task2.Services;

public class WorkoutService : IWorkoutService
{
    private readonly AppDbContext _context;

    public WorkoutService(AppDbContext context)
    {
        _context = context;
    }

    public List<Workout> GetAll()
        => _context.Workouts.ToList();

    public Workout? GetById(int id)
        => _context.Workouts.FirstOrDefault(w => w.Id == id);

    public void Add(Workout workout)
    {
        _context.Workouts.Add(workout);
        _context.SaveChanges();
    }
}