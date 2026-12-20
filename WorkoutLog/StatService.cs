using Microsoft.EntityFrameworkCore;

public  class StatsService
{
    private readonly WorkoutLogDbContext _dbContext;
    public StatsService(WorkoutLogDbContext dbContext)
    {
        _dbContext=dbContext;
    }
    public async Task<int> ReturnTotal()
    {
        int total = await _dbContext.Workouts.SumAsync(w=>w.DurationMinutes);
        return total;
    }
}


