using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.Security.Claims;
using Microsoft.IdentityModel.JsonWebTokens;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var authGroup = app.MapGroup("/auth");
        authGroup.MapGet("/me", Ok<object>(ClaimsPrincipal user)=>
        {
            string? role = user.FindFirstValue(ClaimTypes.Role);
            return TypedResults.Ok<object>(new{user.Identity?.Name, role});
        }).RequireAuthorization();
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
            SymmetricSecurityKey newKey =  new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
            SigningCredentials cred = new SigningCredentials(newKey, SecurityAlgorithms.HmacSha256);
            var identity = new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.Name, dto.Username),
                new Claim(ClaimTypes.Role, role)
            });
            SecurityTokenDescriptor securityTokenDescriptor = new SecurityTokenDescriptor{Subject = identity, Issuer=issuer, Audience = audience, Expires = DateTime.UtcNow.AddMinutes(30), SigningCredentials=cred};
            JsonWebTokenHandler jsonWebToken = new JsonWebTokenHandler();
            var token =jsonWebToken.CreateToken(securityTokenDescriptor);
            return TypedResults.Ok(token);
        });
    }
}