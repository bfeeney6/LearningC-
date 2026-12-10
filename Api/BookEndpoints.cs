using Api.Migrations;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;


public static class BookEndpoints
{
    public static void MapBookEndpoints(this IEndpointRouteBuilder app)
    {
        var bookRoutes = app.MapGroup("/books").WithTags("Books");
        bookRoutes.MapGet("/", async Task<Results<Ok<List<BookDto>>,ProblemHttpResult>>(BooksDbContext booksDbContext, string? Title, string? sortBy, int page=1, int pageSize=10)=>
        {
            if(page<1 ||pageSize<1 || pageSize > 50)
            {
                return TypedResults.Problem("invalid page number or page size", statusCode:400);
            }
             IQueryable<Book> query =  booksDbContext.Books;
            if (Title != null)
            {
               
                query =  query.Where(b=> b.Title.Contains(Title));
                
            }
            if(string.Equals(sortBy, "Title", StringComparison.OrdinalIgnoreCase))
            {
               query = query.OrderBy(b=>b.Title); 
            }
            else if (string.Equals(sortBy, "Pages", StringComparison.OrdinalIgnoreCase))
            {
                query = query.OrderBy(b=>b.Pages); 
            }
            else
            {
                query = query.OrderBy(b=>b.Id); 
            }
            var num = (page-1)*pageSize;
            query=query.Skip(num).Take(pageSize);
            var result =await  query.Select(b=>new BookDto(b.Id, b.Title, b.Pages, b.Author!.Name)).ToListAsync();
            
            return TypedResults.Ok(result);
            
        }
        ).ProducesProblem(StatusCodes.Status400BadRequest)
        .WithSummary("get all books");
        bookRoutes.MapGet("/{id}", async Task<Results<Ok<BookDto>, NotFound>>(BooksDbContext booksDbContext, int id) =>
        {
        var book = await booksDbContext.Books.Include(b=>b.Author).FirstOrDefaultAsync(b=>b.Id==id);
        // var book = await booksDbContext.Books.FindAsync(id);
        if(book !=null)
        {
        BookDto bookDto =  new BookDto(book.Id, book.Title, book.Pages, book.Author?.Name);
        return TypedResults.Ok(bookDto);  
        }
        else
        {
        return TypedResults.NotFound();
        }

        }).WithSummary("get 1 book by id");
        bookRoutes.MapGet("/raw", async (BooksDbContext booksDbContext, string title) =>
        {
            var books = await booksDbContext.Books.FromSql($"Select * from Books WHERE Title = {title}").ToListAsync();
            return TypedResults.Ok(books.Select(b=>new BookDto(b.Id, b.Title, b.Pages, null)));
        }).WithSummary("get books with title using raw sql");

        
        bookRoutes.MapPost("/", async Task<Results<ProblemHttpResult, Created<BookDto>>>(ILogger<Program> logger, BooksDbContext booksDbContext, CreateBookDto dto) =>
        {
        var newBook =new Book(0, dto.Title, dto.Pages){AuthorId=dto.AuthorId};
            if (dto.AuthorId != null)
            {
                var ans =await booksDbContext.Authors.AnyAsync(a=>a.Id ==dto.AuthorId);
                if (ans == false)
                {   
                logger.LogWarning("author {AuthorId} does not exist for title {Title}", dto.AuthorId, dto.Title);
                return TypedResults.Problem($"Author {dto.AuthorId} does not exist ",statusCode:400);
                }
            }
        booksDbContext.Books.Add(newBook);
        await booksDbContext.SaveChangesAsync();
        await booksDbContext.Entry(newBook).Reference(b=>b.Author).LoadAsync();
        BookDto bookDto = new BookDto(newBook.Id, newBook.Title, newBook.Pages, newBook.Author?.Name);
        return TypedResults.Created($"/books/{bookDto.Id}",bookDto);
        }).ProducesProblem(StatusCodes.Status400BadRequest)
         .WithSummary("post new book");  

        bookRoutes.MapPut("/{id}", async Task<Results<ProblemHttpResult,NoContent, NotFound>>(int id,ILogger<Program>logger, UpdateBookDto dto, BooksDbContext booksDbContext)=>
        {
        var bookPrev = await booksDbContext.Books.FindAsync(id);
       
        if (bookPrev != null)
        {
               
                if (dto.AuthorId != null)
                {
                    var ans = await booksDbContext.Authors.AnyAsync(a=>a.Id==dto.AuthorId);
            
                    if (ans == false)
                    {
                        logger.LogWarning("author {AuthorId} doesnt exist for book {BookId}", dto.AuthorId, id);
                        return TypedResults.Problem($"Author {dto.AuthorId} is not found", statusCode:400);
                    }
                }
        bookPrev.Title=dto.Title ;
        bookPrev.AuthorId=dto.AuthorId;
        bookPrev.Pages=dto.Pages;

        try
        {
                    await booksDbContext.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            logger.LogError(ex, "saving changes failed for {BookId}", id);
            return TypedResults.Problem($"database update failed for {id}", statusCode:500);
        }
        
        logger.LogInformation("Book {BookId} was updated", id);
        return TypedResults.NoContent();
        }
        else
        {
        return TypedResults.NotFound();
        }
        }).ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem( StatusCodes.Status500InternalServerError)
        .WithSummary("update book by id");


        bookRoutes.MapDelete("/{id}", async Task<Results<NoContent, NotFound>>(BooksDbContext booksDbContext, int id)=>
        {
        var book =await booksDbContext.Books.FindAsync(id);
        if (book != null)
        {
        booksDbContext.Books.Remove(book);
        await booksDbContext.SaveChangesAsync();
        return TypedResults.NoContent();
        }
        else
        {
        return TypedResults.NotFound();
        }
        }).WithSummary("delete book by id")
        .RequireAuthorization(policy=>policy.RequireRole("Admin"));


   


    }
}   