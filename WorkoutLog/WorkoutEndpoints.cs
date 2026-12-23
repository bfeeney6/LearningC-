
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

public static class WorkoutEndpoints
{
    public static void MapWorkoutEndpoints(this IEndpointRouteBuilder app )
    {
       var workoutGroup = app.MapGroup("/workouts");
       workoutGroup.MapGet("/", async Task<Results<ProblemHttpResult, Ok<List<WorkoutDto>>>>(WorkoutLogDbContext dbContext, string? name, string? sortBy, int page=1, int pageSize=10) =>
       {
            if(page<1 || pageSize < 1 || pageSize > 50)
           {
               return TypedResults.Problem(statusCode:400);
           }

            var query =  dbContext.Workouts.AsQueryable();
            if(!string.IsNullOrWhiteSpace(name)){
                query = query.Where(n=>n.Name.Contains(name));
            }
            if(string.Equals(sortBy, "date", StringComparison.OrdinalIgnoreCase))
           {
               query=query.OrderBy(q=>q.Date);
           }
           else if(string.Equals(sortBy, "duration", StringComparison.OrdinalIgnoreCase))
           {
               query=query.OrderBy(o=>o.DurationMinutes);
           }
           else
           {
               query = query.OrderBy(a=>a.Id);
           }
           query = query.Skip((page-1)*pageSize).Take(pageSize);
            var answ = await query.Select(a=>new WorkoutDto(a.Id, a.Date, a.Name, a.DurationMinutes, a.Notes)).ToListAsync();
             return TypedResults.Ok(answ);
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
       workoutGroup.MapPost("/", async Task<Results<Created<WorkoutDto>, ProblemHttpResult>>(WorkoutLogDbContext dbContext, CreateWorkoutDto dto ) =>
       {
           if (dto.Date > DateTime.Today)
           {
               return TypedResults.Problem(statusCode:400, detail:"The date cant be in the future");
           }
           Workout workout = new Workout(dto.Date, dto.Name, dto.DurationMinutes, dto.Notes);
           dbContext.Workouts.Add(workout);
           try
           {
              await dbContext.SaveChangesAsync(); 
              
           }
           catch(DbUpdateException )
           {
              return TypedResults.Problem(statusCode:409, detail:"couldnt save to db");
           }
           
           WorkoutDto workdto = new WorkoutDto(workout.Id, workout.Date, workout.Name, workout.DurationMinutes, workout.Notes);
           return TypedResults.Created($"/workouts/{workout.Id}",workdto );
       }).ProducesProblem(409);
       workoutGroup.MapGet("/stats", async Task<Ok<object>> (StatsService service) =>
       {
           int tot = await service.ReturnTotal();
           return TypedResults.Ok<object>(new {TotalMinutes= tot});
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