using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;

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
}