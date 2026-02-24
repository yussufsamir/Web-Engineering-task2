using task2.Interfaces;
using task2.Models;
namespace task2.Services;

public class WorkoutService : IWorkoutService
{
    private static readonly List<Workout> _workouts = new()
    {
        new Workout { Id = 1, Title = "CrossFit WOD", DurationMinutes = 45 },
        new Workout { Id = 2, Title = "Yoga Flow", DurationMinutes = 60 }
    };
    private static int _nextId = 3;


    public List<Workout> GetAll() => _workouts;

    public Workout? GetById(int id) => _workouts.FirstOrDefault(w => w.Id == id);

    public void Add(Workout workout)
    {
        workout.Id = _nextId++;
        _workouts.Add(workout);
    }
}