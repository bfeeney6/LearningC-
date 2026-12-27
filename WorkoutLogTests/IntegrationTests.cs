using System.Diagnostics.CodeAnalysis;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Azure;
using Microsoft.Extensions.DependencyInjection;

public class IntegrationTests
{
    [Fact]
    public async Task GetWorkouts()
    {
        var factory = new TestApiFactory();
        var client = factory.CreateClient();
        var response = await client.GetAsync("/workouts");
        Assert.Equal(HttpStatusCode.OK,response.StatusCode );
    }
    [Fact]
     public async Task GetWorkoutNotFound()
    {
        var factory = new TestApiFactory();
        var client = factory.CreateClient();
        var response = await client.GetAsync("/workouts/999999");
        Assert.Equal(HttpStatusCode.NotFound,response.StatusCode );
    }
    [Fact]
      public async Task GetWorkoutUnAuthorised()
    {
        var factory = new TestApiFactory();
        var client = factory.CreateClient();
        var response = await client.DeleteAsync("/workouts/1");
        Assert.Equal(HttpStatusCode.Unauthorized,response.StatusCode );
    }
     [Fact]
     public async Task GetWorkoutPageZero()
    {
        var factory = new TestApiFactory();
        var client = factory.CreateClient();
        var response = await client.GetAsync("/workouts/?page=0");
        Assert.Equal(HttpStatusCode.BadRequest,response.StatusCode );
    }
    [Fact]
     public async Task DeleteWorkoutAsGuest()
    {
        var factory = new TestApiFactory();
        var client = factory.CreateClient();
        LoginDto dto = new LoginDto("guest", "guest123");
        var loginResponse = await client.PostAsJsonAsync("/auth/login",dto );
        var token = await loginResponse.Content.ReadFromJsonAsync<string>();
        client.DefaultRequestHeaders.Authorization=new AuthenticationHeaderValue("Bearer",token);
        var response = await client.DeleteAsync("/workouts/1");
        Assert.Equal(HttpStatusCode.Forbidden,response.StatusCode );
    }


[Fact]
public async Task PostWorkoutAsGuestSuccess()
    {
        var factory = new TestApiFactory();
        var client = factory.CreateClient();
        LoginDto dto = new LoginDto("guest", "guest123");
        var loginResponse = await client.PostAsJsonAsync("/auth/login", dto);
        var token = await loginResponse.Content.ReadFromJsonAsync<string>();
        client.DefaultRequestHeaders.Authorization=new AuthenticationHeaderValue("Bearer",token);
        DateTime date = new DateTime(2025,1,1);
        CreateWorkoutDto workoutDto = new CreateWorkoutDto(date, "ben", 30, "work hard");
        var workoutResponse = await client.PostAsJsonAsync("/workouts", workoutDto);
        Assert.Equal(HttpStatusCode.Created, workoutResponse.StatusCode);
    }
    [Fact]
    public async Task DeleteSeededData()
    {
        var factory = new TestApiFactory();
        int workoutId;
        using (var scope = factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<WorkoutLogDbContext>();
            Workout w = new Workout(DateTime.Now, "ben", 30, "work");
            db.Workouts.Add(w);
            await db.SaveChangesAsync();
            workoutId = w.Id;
        }
        var client = factory.CreateClient();
        LoginDto dto = new LoginDto("ben", "password123");
        var loginResponse = await client.PostAsJsonAsync("/auth/login", dto);
        var token = await loginResponse.Content.ReadFromJsonAsync<string>();
        client.DefaultRequestHeaders.Authorization=new AuthenticationHeaderValue("Bearer", token);
        var response = await client.DeleteAsync($"/workouts/{workoutId}");
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }
    
}