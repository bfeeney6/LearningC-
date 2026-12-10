using Microsoft.EntityFrameworkCore;
public class BooksDbContext : DbContext
{
    public DbSet<Book>Books {get;set;}
    public DbSet<Author>Authors{get;set;}
    public DbSet<Review> Reviews{get;set;}
    public BooksDbContext(DbContextOptions<BooksDbContext> options):base(options)

    {
        
    }
}