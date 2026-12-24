using Microsoft.AspNetCore.Http.HttpResults;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var authGroup = app.MapGroup("/auth");
        
        authGroup.MapPost("/login", Results<Ok<string>, UnauthorizedHttpResult> (LoginDto dto, IConfiguration config) =>
        {
            string? role = null;
            if(dto.Username == "ben" && dto.Password == "password123")
            {
                role = "Admin";
            }
            else if(dto.Username == "guest" && dto.Password == "guest123")
            {
                role = "User";
            }
            if (role == null)
            {
                return TypedResults.Unauthorized();
            }
            var key = config["Jwt:Key"]??throw new InvalidOperationException("Key missing");
            var issuer = config["Jwt:Issuer"]??throw new InvalidOperationException("Issuer missing");
            var audience = config["Jwt:Audience"]??throw new InvalidOperationException("Audience missing");
            return TypedResults.Ok(role);
        });
    }
}