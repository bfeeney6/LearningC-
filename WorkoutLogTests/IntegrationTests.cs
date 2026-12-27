using System.Reflection;

public class IntegrationTests
{
    [Fact]
    public async Task<List<WorkoutDto>> GetWorkouts()
    {
        var factory = new TestApiFactory();
        Workout w = new Workout()
        factory._db.add(w);
        List<WorkoutDto> workouts =factory._service.GetWorkouts();
        Assert.equal()
    }
}