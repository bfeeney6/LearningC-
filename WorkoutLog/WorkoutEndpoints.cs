
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

public static class WorkoutEndpoints
{
    public static void MapWorkoutEndpoints(this IEndpointRouteBuilder app )
    {
       var workoutGroup = app.MapGroup("/workouts");
       workoutGroup.MapGet("/", async Task<Ok<List<WorkoutDto>>>(WorkoutLogDbContext dbContext) =>
       {
            var workouts = await dbContext.Workouts.Select(a=>new WorkoutDto(a.Id, a.Date, a.Name, a.DurationMinutes, a.Notes)).ToListAsync();
           return TypedResults.Ok(workouts);
       }).WithTags("Workouts");
       workoutGroup.MapGet("/{id}", async Task<Results<Ok<WorkoutDto>, NotFound>>(WorkoutLogDbContext dbContext, int id) =>
       {
           var workout = await dbContext.Workouts.FindAsync(id);
           if (workout == null)
           {
               return TypedResults.NotFound();
           }
           WorkoutDto dto = new WorkoutDto(workout.Id, workout.Date, workout.Name, workout.DurationMinutes, workout.Notes);
           return TypedResults.Ok(dto);
       });
    } 
    
    
}