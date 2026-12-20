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
        exerciseGroup.MapPost("/", async Task<Results<NotFound, Created<ExerciseDto>>>(WorkoutLogDbContext dbContext, int workoutId, CreateExerciseDto dto) =>
        {
            var workout = await dbContext.Workouts.FindAsync(workoutId);
            if (workout == null)
            {
                return TypedResults.NotFound();
            }
            Exercise ex = new Exercise(dto.Name, dto.Sets, dto.Reps, dto.WeightKg, workoutId);
            workout.Exercises.Add(ex);
            dbContext.Exercises.Add(ex);
            await dbContext.SaveChangesAsync();
            ExerciseDto exDto = new ExerciseDto(ex.Id, ex.Name, ex.Sets, ex.Reps, ex.WeightKg, ex.WorkoutId);
            return TypedResults.Created($"/workouts/{workoutId}/exercises/{ex.Id}", exDto);
        });
    }
}