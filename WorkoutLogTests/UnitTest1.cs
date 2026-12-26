using Microsoft.EntityFrameworkCore;

namespace WorkoutLogTests
{

    public class WorkoutLogTests
    {
        private readonly WorkoutLogDbContext _db;
        private readonly StatsService _service;
        public WorkoutLogTests()
        {
             var options = new DbContextOptionsBuilder<WorkoutLogDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
             _db = new WorkoutLogDbContext(options);
             _service = new StatsService(_db);
        }
        [Fact]
        public async Task StatService_FewWorkouts_ReturnsTotal()
        {
            //Arrange
            Workout w = new Workout(DateTime.Now, "ben", 30, "was tough");
            Workout x = new Workout(DateTime.Now, "sam", 30, "was easy");
            Workout y = new Workout(DateTime.Now, "jon", 30, "was hard");
            _db.Workouts.Add(w);
            _db.Workouts.Add(y);
            _db.Workouts.Add(x);
            await _db.SaveChangesAsync();
            //Act
            int total = await _service.ReturnTotal();
            //Assert
            Assert.Equal(90, total);
        }
        [Fact]
        public async Task StatService_NoWorkouts_ReturnsTotal()
        {
            //Arrange

 

            //Act
            int total = await _service.ReturnTotal();
            //Assert
            Assert.Equal(0,total);
        }
    }
}
