
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.IdentityModel.Tokens.Experimental;
using Microsoft.OpenApi;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi(options =>
{
    // stops Swagger rejecting number boxes like id
    options.OpenApiVersion = OpenApiSpecVersion.OpenApi3_0;

    // edit the API description before Swagger reads it
    options.AddDocumentTransformer((document, context, cancellationToken) =>
    {
        // 1. describe the lock: a JWT sent as a Bearer token
        document.Components ??= new OpenApiComponents();
        document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();
        document.Components.SecuritySchemes["Bearer"] = new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT"
        };

        // 2. tell Swagger to use that lock on every endpoint
        document.Security ??= [];
        document.Security.Add(new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference("Bearer", document)] = []
        });

        return Task.CompletedTask;
    });
});
var connectionString = builder.Configuration.GetConnectionString("WorkoutLogs")??throw new InvalidOperationException("connection string not right");
builder.Services.AddDbContext<WorkoutLogDbContext>(options=>options.UseSqlServer(connectionString));
builder.Services.AddValidation();
builder.Services.AddProblemDetails();
// Scoped: it holds a DbContext (Scoped), so one per request. A Singleton would keep a dead DbContext.
builder.Services.AddScoped<StatsService>();
var allowedOrigins =builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()??[];
builder.Services.AddCors(options=>options.AddPolicy("AllowFrontend", policy=>policy.WithOrigins(allowedOrigins).AllowAnyHeader().AllowAnyMethod()));
var key = builder.Configuration["Jwt:Key"]??throw new InvalidOperationException("missing key");
var issuer = builder.Configuration["Jwt:Issuer"]??throw new InvalidOperationException("missing issuer");
var audience = builder.Configuration["Jwt:Audience"]??throw new InvalidOperationException("missing audience");
SymmetricSecurityKey newKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options => {
    options.TokenValidationParameters= new TokenValidationParameters
{
    ValidIssuer=issuer,
    ValidAudience=audience,
    IssuerSigningKey=newKey
};
});
builder.Services.AddAuthorization();
var app = builder.Build();


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options=>options.SwaggerEndpoint("/openapi/v1.json", "v1"));
}

app.UseHttpsRedirection();
app.UseCors("AllowFrontend");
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
app.MapAuthEndpoints();
app.MapWorkoutEndpoints();
app.MapExerciseEndpoints();
app.UseAuthentication();
app.UseAuthorization();
app.Run();

internal record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}

