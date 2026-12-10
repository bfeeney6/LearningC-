using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.Security.Claims;
using Microsoft.IdentityModel.JsonWebTokens;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
       var authRoutes = app.MapGroup("/auth").WithTags("Auth"); 
       authRoutes.MapGet("/me", (ClaimsPrincipal user)=>
       {
           return TypedResults.Ok($"you are signed in as {user.Identity?.Name} with role {user.IsInRole("Admin")}");
          
       }).RequireAuthorization();
       authRoutes.MapPost("/login", Results<Ok<string>, UnauthorizedHttpResult>(LoginDto dto, IConfiguration config)=>
       {
            string? role = null;
           if(dto.Username=="ben" && dto.Password == "password123")
           {
                role = "Admin";
           }
           else if(dto.Username=="guest" && dto.Password == "guest123")
           {
            role = "User";  
           }
           if (role is not null)
           {
             var jwtKey = config["Jwt:Key"]??throw new InvalidOperationException("Jwt:Key missing");
                var jwtIssuer = config["Jwt:Issuer"]??throw new InvalidOperationException("Jwt:Issuer missing");
                var jwtAudience = config["Jwt:Audience"]??throw new InvalidOperationException("Jwt:Audience missing");
               var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
               var signingCredentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);
               var tokenDescriptor = new SecurityTokenDescriptor
               {
                   Subject= new ClaimsIdentity([new Claim(ClaimTypes.Name, dto.Username), new Claim(ClaimTypes.Role, role)]),
                   Issuer = jwtIssuer,
                   Audience = jwtAudience,
                   Expires= DateTime.UtcNow.AddMinutes(30),
                    SigningCredentials=signingCredentials
               };
               var handler = new JsonWebTokenHandler();
               var token = handler.CreateToken(tokenDescriptor);     
               return TypedResults.Ok(token);
           }
           return TypedResults.Unauthorized();
       });
    }
    public record LoginDto(string Username,string Password);
    
}