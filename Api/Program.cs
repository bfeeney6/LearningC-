using System.ComponentModel.DataAnnotations;
using System.Diagnostics.Eventing.Reader;
using System.Diagnostics.Metrics;
using System.Globalization;
using System.Reflection.Metadata.Ecma335;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.OpenApi;
using Microsoft.IdentityModel.Tokens;   // TokenValidationParameters, SymmetricSecurityKey
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.Identity.Client;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi(options =>
{
    options.OpenApiVersion = OpenApiSpecVersion.OpenApi3_0;
    options.AddDocumentTransformer((document, context, cancellationToken) =>
    {
        // 1. describe the scheme: "Bearer tokens in the Authorization header"
        document.Components ??= new OpenApiComponents();
        document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();
        document.Components.SecuritySchemes["Bearer"] = new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT"
        };

        // 2. say the whole API uses that scheme
        document.Security ??= [];
        document.Security.Add(new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference("Bearer", document)] = []
        });

        return Task.CompletedTask;
    });
});
builder.Services.AddSingleton<CounterService>();
builder.Services.AddValidation();

var allowedOrigins= builder.Configuration.GetSection("Cors:allowedOrigins").Get<string[]>()??[];
var jwtKey = builder.Configuration["Jwt:Key"]??throw new InvalidOperationException("Jwt:Key missing");
var jwtIssuer = builder.Configuration["Jwt:Issuer"]??throw new InvalidOperationException("Jwt:Issuer missing");
var jwtAudience = builder.Configuration["Jwt:Audience"]??throw new InvalidOperationException("Jwt:Audience missing");
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
{
    options.TokenValidationParameters=new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidIssuer= jwtIssuer,

        ValidateAudience = true,
        ValidAudience= jwtAudience,

        ValidateLifetime=true,

        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
    
    };
});
builder.Services.AddAuthorization();
builder.Services.AddCors(options=>
{
    options.AddPolicy("AllowFrontend", policy=>
    policy.WithOrigins(allowedOrigins).AllowAnyHeader().AllowAnyMethod() );
});
var connectionString = builder.Configuration.GetConnectionString("BooksDb")?? throw new InvalidOperationException("connection string booksdb missing");
builder.Services.AddDbContext<BooksDbContext>(options=>options.UseSqlServer(connectionString));
builder.Services.AddProblemDetails();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options=>options.SwaggerEndpoint("/openapi/v1.json", "v1"));
}
app.UseCors("AllowFrontend");
app.UseAuthentication();
app.UseAuthorization();
app.UseHttpsRedirection();
app.UseExceptionHandler();
var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    var forecast = Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast");

app.MapGet("/hello", ()=>
{
    return "Hello from my API!";
}
);

app.MapGet("/hello/{name}", (string name)=>{
    return $"Hello {name}";
});
app.MapGet("/repeat", (string word, int times=1)=>
{
    string result = "";
for(int number=0; number<times;number++)
{
    result= result+word;
}
return result;
}

);  
app.MapGet("/book", () =>new Book(4,"Narnia",  89));
app.MapGet("/count", (CounterService counterService)=>counterService.Next());
app.MapAuthEndpoints();
app.MapBookEndpoints();
app.MapAuthorEndpoints();
app.MapReviewEndpoints();


app.Run();

internal record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
public record BookDto(int Id, string Title, int Pages, string? AuthorName);
public record CreateBookDto([Required][MaxLength(200)]string Title,  [Range(1,1000)]int Pages, int? AuthorId);
public record UpdateBookDto([Required][MaxLength(200)]string Title,  [Range(1,1000)]int Pages, int? AuthorId);
public record CreateAuthorDto( [Required][MaxLength(200)] string Name);
public record AuthorDto(int Id, string Name );
public record CreateReviewDto(int Rating, string Comment);
public record ReviewDto(int Id, int Rating, string Comment, string BookTitle);

[Index(nameof(Title))]
public class Book
{
    public int Id {get;set;}

    [Required][MaxLength(200)]public string Title{get;set;}
    public int? AuthorId {get;set;}
    public Author? Author{get;set;}
    [Range(1,1000)]public int Pages{get;set;}
    public Book(int id, string title,  int pages)
    {
        Id =id;
        Title=title;
        Pages = pages;
    }
    
}