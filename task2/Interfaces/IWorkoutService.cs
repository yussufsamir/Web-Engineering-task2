using task2.Models;

namespace task2.Interfaces;

public interface IWorkoutService
{
    List<Workout> GetAll();
    Workout? GetById(int id);
    void Add(Workout workout);
}