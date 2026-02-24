using Microsoft.AspNetCore.Mvc;
using task2.Interfaces;
using task2.Models;

namespace task2.Controllers;

[Route("workouts")]
[ApiController]
public class WorkoutsController : ControllerBase
{
    private readonly IWorkoutService workoutService;

    public WorkoutsController(IWorkoutService workoutService)
    {
        this.workoutService = workoutService;
    }

    
    [HttpGet]
    public IActionResult GetAllWorkouts()
    {
        var workouts = workoutService.GetAll();
        return Ok(workouts);
    }

    
    [HttpGet("{id}")]
    public IActionResult GetWorkoutById(int id)
    {
        var workout = workoutService.GetById(id);

        if (workout == null)
            return NotFound();

        return Ok(workout);
    }

    [HttpPost]
    public IActionResult AddWorkout(Workout workout)
    {
        workoutService.Add(workout);
        return Ok(workout);
    }
}