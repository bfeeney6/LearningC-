using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;

public class TestApiFactory:WebApplicationFactory<Program>
{
        private readonly string _dbName = Guid.NewGuid().ToString();
        protected override void ConfigureWebHost(IWebHostBuilder builder){
        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<DbContextOptions<WorkoutLogDbContext>>();
            services.RemoveAll<IDbContextOptionsConfiguration<WorkoutLogDbContext>>();
            services.AddDbContext<WorkoutLogDbContext>(options=>options.UseInMemoryDatabase(_dbName));
        });

        }
        
   
}