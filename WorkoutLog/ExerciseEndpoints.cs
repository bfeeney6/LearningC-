using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

public static class ExerciseEndpoints
{
    public static void MapExerciseEndpoints(this IEndpointRouteBuilder app){
        var exerciseGroup = app.MapGroup("/workouts/{workoutId}/exercises").WithTags("Exercises");
        exerciseGroup.MapGet("/",async Task<Results<NotFound, Ok<List<ExerciseDto>>>> (int workoutId, WorkoutLogDbContext dbContext) =>
        {
            var workout = await dbContext.Workouts.FindAsync(workoutId);
            if (workout == null)
            {
                return TypedResults.NotFound();
            }
            var exercises = await dbContext.Exercises.Where(w=>w.WorkoutId==workoutId).Select(e=>new ExerciseDto(e.Id,e.Name,e.Sets,e.Reps, e.WeightKg, e.WorkoutId)).ToListAsync();
            return TypedResults.Ok(exercises);
        });
    }
}