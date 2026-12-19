using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore;

public class WorkoutLogDbContext : DbContext
{
    public DbSet<Workout>Workouts{get;set;}
    public DbSet<Exercise> Exercises{get;set;}
    public WorkoutLogDbContext(DbContextOptions<WorkoutLogDbContext>options) : base(options)
    {
        
    }
}
