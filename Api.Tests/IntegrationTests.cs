using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using System.Net.Http.Json;
using System.Net.Http.Headers;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection.Extensions;
using System.Security.Principal;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore.Metadata;
using System.Data.Common;
namespace Api.Tests;

public class IntegrationTests
{
    [Fact]
    public async Task GetCount_FirstCall_ReturnsOne()
    {
        // Arrange
        using var factory = new TestApiFactory();
        var client = factory.CreateClient();

        // Act
        var response = await client.GetAsync("/count");

        // Assert
        string body = await response.Content.ReadAsStringAsync();
        Assert.Equal("1", body);
    }
    [Fact]
    public async Task DeleteBook_NoToken_ReturnsUnauthorized()
    {
        //arrange
        using var factory = new TestApiFactory();
        var client = factory.CreateClient();

        //act
        var response = await client.DeleteAsync("/books/9999");

        //assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
    [Fact]
    public async Task Login_ValidCredentials_ReturnsOk()
    {
          //arrange
        using var factory = new TestApiFactory();
        var client = factory.CreateClient();

           //act
        var response = await client.PostAsJsonAsync("/auth/login",new AuthEndpoints.LoginDto("ben", "password123"));

        //assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
    [Fact]
    public async Task Login_WrongPassword_ReturnsUnauthorised()
    {
          //arrange
        using var factory = new TestApiFactory();
        var client = factory.CreateClient();

           //act
        var response = await client.PostAsJsonAsync("/auth/login",new AuthEndpoints.LoginDto("ben", "wrongpassword123"));

        //assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
    [Fact]
    public async Task  DeleteBook_GuestToken_ReturnsForbidden()
    {
        //arrange
        using var factory = new TestApiFactory();
        var client = factory.CreateClient();
        var loginResponse = await client.PostAsJsonAsync("/auth/login",new AuthEndpoints.LoginDto("guest", "guest123"));
        string? token = await loginResponse.Content.ReadFromJsonAsync<string>();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        //act
        var response = await client.DeleteAsync("/books/9999");

        //assert
        Assert.False(string.IsNullOrEmpty(token));
        Assert.Equal(HttpStatusCode.Forbidden,response.StatusCode);
    }
    [Fact]
    public async Task  DeleteBook_AdminToken_MissingBook_ReturnsNotFound()
    {
        //arrange
        using var factory = new TestApiFactory();
        var client = factory.CreateClient();
        var loginResponse = await client.PostAsJsonAsync("/auth/login",new AuthEndpoints.LoginDto("ben", "password123"));
        string? token = await loginResponse.Content.ReadFromJsonAsync<string>();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        //act
        var response = await client.DeleteAsync("/books/9999");

        //assert
        Assert.False(string.IsNullOrEmpty(token));
        Assert.Equal(HttpStatusCode.NotFound,response.StatusCode);
    }
    [Fact]
    public async Task GetBooks_EmptyTestDatabase_ReturnsEmptyList()
    {
         using var factory = new TestApiFactory();
        var client = factory.CreateClient();
       
        //act
        var response = await client.GetAsync("/books");

        //assert
        string body = await response.Content.ReadAsStringAsync();
        Assert.Equal("[]",body);
    }
    [Fact]
    public async Task DeleteBook_AdminToken_ExistingBook_ReturnsNoContent()
    {
        //arrange
        using var factory = new TestApiFactory();
        int bookId;
        using(var scope = factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<BooksDbContext>();
            var book = new Book(0, "test book", 100);
            db.Books.Add(book);
            await db.SaveChangesAsync();
            bookId = book.Id;

        }
        var client = factory.CreateClient();
        var loginResponse = await client.PostAsJsonAsync("/auth/login",new AuthEndpoints.LoginDto("ben", "password123"));
        string? token = await loginResponse.Content.ReadFromJsonAsync<string>();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        //act
        var response = await client.DeleteAsync($"/books/{bookId}");
        //assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }
}