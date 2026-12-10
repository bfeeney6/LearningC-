
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Api.Tests;
using Microsoft.Extensions.DependencyInjection;
namespace Api.Tests;

public class ReviewTests
{
    [Fact]
 public async Task PostReview_NoToken_ReturnsUnauthenticated()
{
    using var factory = new TestApiFactory();
    var client = factory.CreateClient();

    var response = await client.PostAsJsonAsync("/books/1/reviews", new CreateReviewDto(5, "here we go" ));
    Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
} 
 [Fact]
 public async Task PostReview_InvalidRating_ReturnsBadRequest()
{
    using var factory = new TestApiFactory();
    int bookId;
    using (var scope = factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<BooksDbContext>();
            var book = new Book(0, "the lion", 200);
            db.Books.Add(book);
            await db.SaveChangesAsync();
            bookId = book.Id;
        }
    var client = factory.CreateClient();
    var loginResponse = await client.PostAsJsonAsync("/auth/login/", new AuthEndpoints.LoginDto("guest", "guest123"));
    string? token = await loginResponse.Content.ReadFromJsonAsync<string>();
    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
    

    var response = await client.PostAsJsonAsync($"/books/{bookId}/reviews", new CreateReviewDto(9, "here we go" ));
    Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
} 
 [Fact]
 public async Task PostReview_Guest_ReturnsCreated()
{
    using var factory = new TestApiFactory();
    int bookId;
     using (var scope = factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<BooksDbContext>();
            var book = new Book(0, "the lion", 200);
            db.Books.Add(book);
            await db.SaveChangesAsync();
            bookId = book.Id;
        }
    var client = factory.CreateClient();
    var loginResponse = await client.PostAsJsonAsync("/auth/login/", new AuthEndpoints.LoginDto("guest", "guest123"));
    string? token = await loginResponse.Content.ReadFromJsonAsync<string>();
    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

    var response = await client.PostAsJsonAsync($"/books/{bookId}/reviews", new CreateReviewDto(1, "here we go" ));
    Assert.Equal(HttpStatusCode.Created, response.StatusCode);
} 
 [Fact]
 public async Task GetReview_DoesntExist_ReturnsNotFound()
{
    using var factory = new TestApiFactory();
    var client = factory.CreateClient();

    var response = await client.GetAsync("/books/9999/reviews");
    Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
} 

}
 