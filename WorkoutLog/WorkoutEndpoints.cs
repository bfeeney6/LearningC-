
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

public static class WorkoutEndpoints
{
    public static void MapWorkoutEndpoints(this IEndpointRouteBuilder app )
    {
       var workoutGroup = app.MapGroup("/workouts").WithTags("Workouts");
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
           }).WithSummary("Get all Workouts").ProducesProblem(400);
       workoutGroup.MapGet("/raw", async Task<Ok<List<WorkoutDto>>>(string? name, WorkoutLogDbContext dbContext) =>
       {
           IQueryable<Workout> query =  dbContext.Workouts.FromSql($"Select * from workouts where workouts.Name ={name}");
           List<WorkoutDto>dtos = await query.Select(query=>new WorkoutDto(query.Id, query.Date, query.Name, query.DurationMinutes, query.Notes)).ToListAsync();
            return TypedResults.Ok(dtos);
       });
       workoutGroup.MapGet("/{id}", async Task<Results<Ok<WorkoutDto>, NotFound>>(WorkoutLogDbContext dbContext, int id, ILogger<Program>logger) =>
       {
           var workout = await dbContext.Workouts.FindAsync(id);
           if (workout == null)
           {
                logger.LogWarning("Workout {WorkoutId} not found ", id);
               return TypedResults.NotFound();
           }
           WorkoutDto dto = new WorkoutDto(workout.Id, workout.Date, workout.Name, workout.DurationMinutes, workout.Notes);
           return TypedResults.Ok(dto);
       }).WithSummary("get workout");
       workoutGroup.MapPost("/", async Task<Results<Created<WorkoutDto>, ProblemHttpResult>>(WorkoutLogDbContext dbContext, CreateWorkoutDto dto, ILogger<Program>logger ) =>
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
              logger.LogInformation("{WorkoutId} is saved", workout.Id);
           }
           catch(DbUpdateException ex)
           {
                logger.LogError(ex, "{WorkoutName} couldnt save", workout.Name);
              return TypedResults.Problem(statusCode:409, detail:"couldnt save to db");
           }
           
           WorkoutDto workdto = new WorkoutDto(workout.Id, workout.Date, workout.Name, workout.DurationMinutes, workout.Notes);
           return TypedResults.Created($"/workouts/{workout.Id}",workdto );
       }).ProducesProblem(409).ProducesProblem(400).WithSummary("post new workout").RequireAuthorization();
       workoutGroup.MapGet("/stats", async Task<Ok<object>> (StatsService service) =>
       {
           int tot = await service.ReturnTotal();
           return TypedResults.Ok<object>(new {TotalMinutes= tot});
       }).WithSummary("get totalmins of all workouts");
       workoutGroup.MapPut("/{id}", async Task<Results<NoContent, NotFound>>(WorkoutLogDbContext dbContext, CreateWorkoutDto dto, int id, ILogger<Program>logger)=>
       {
           var workout = await dbContext.Workouts.FindAsync(id);
           if (workout == null)
           {
            logger.LogWarning("Workout {WorkoutId} not found", id);
               return TypedResults.NotFound();
           }
           workout.Date=dto.Date;
           workout.Name= dto.Name;
           workout.DurationMinutes=dto.DurationMinutes;
           workout.Notes= dto.Notes;
           await dbContext.SaveChangesAsync();
           return TypedResults.NoContent();
       }).WithSummary("update workout").RequireAuthorization();
       workoutGroup.MapDelete("/{id}", async Task<Results<NotFound, NoContent>>(WorkoutLogDbContext dbContext, int id, ILogger<Program>logger)=>
       {
           var workout = await dbContext.Workouts.FindAsync(id);
           if (workout == null)
           {
                logger.LogWarning("Workout {WorkoutId} not found", id);
               return TypedResults.NotFound();
           }
            dbContext.Workouts.Remove(workout);
           await dbContext.SaveChangesAsync();
           logger.LogInformation("Workout {WorkoutId} is gone", workout.Id);
           return TypedResults.NoContent(); 

       }).WithSummary("delete workout").RequireAuthorization(policy=>policy.RequireRole("Admin"));
    } 
    
    
}