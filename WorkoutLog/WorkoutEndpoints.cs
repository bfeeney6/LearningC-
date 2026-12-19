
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
       workoutGroup.MapPost("/", async Task<Created<WorkoutDto>>(WorkoutLogDbContext dbContext, CreateWorkoutDto dto ) =>
       {
           Workout workout = new Workout(dto.Date, dto.Name, dto.DurationMinutes, dto.Notes);
           dbContext.Workouts.Add(workout);
           await dbContext.SaveChangesAsync();
           WorkoutDto workdto = new WorkoutDto(workout.Id, workout.Date, workout.Name, workout.DurationMinutes, workout.Notes);
           return TypedResults.Created($"/workouts/{workout.Id}",workdto );
       });
       workoutGroup.MapPut("/{id}", async Task<Results<NoContent, NotFound>>(WorkoutLogDbContext dbContext, CreateWorkoutDto dto, int id)=>
       {
           var workout = await dbContext.Workouts.FindAsync(id);
           if (workout == null)
           {
               return TypedResults.NotFound();
           }
           workout.Date=dto.Date;
           workout.Name= dto.Name;
           workout.DurationMinutes=dto.DurationMinutes;
           workout.Notes= dto.Notes;
           await dbContext.SaveChangesAsync();
           return TypedResults.NoContent();
       });
       workoutGroup.MapDelete("/{id}", async Task<Results<NotFound, NoContent>>(WorkoutLogDbContext dbContext, int id)=>
       {
           var workout = await dbContext.Workouts.FindAsync(id);
           if (workout == null)
           {
               return TypedResults.NotFound();
           }
            dbContext.Workouts.Remove(workout);
           await dbContext.SaveChangesAsync();
           return TypedResults.NoContent(); 

       });
    } 
    
    
}