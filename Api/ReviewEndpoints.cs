using System.Net;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
public static class ReviewEndpoints
{
    public static void MapReviewEndpoints(this IEndpointRouteBuilder app)
    {
         var reviewRoutes = app.MapGroup("/books/{bookId}/reviews").WithTags("Reviews");
         reviewRoutes.MapGet("/", async Task<Results<Ok<List<ReviewDto>>,NotFound>>(int? minRating,BooksDbContext booksDbContext, int bookId )=>{
            
              var checkBookExists = await booksDbContext.Books.FindAsync(bookId);
             if (checkBookExists == null)
             {
                 return TypedResults.NotFound();
             }
             IQueryable<Review> reviews = booksDbContext.Reviews.Where(r=>r.BookId==bookId);
             if (minRating != null)
             {
                 reviews = reviews.Where(r=>r.Rating>=minRating);
             }
             var result = await reviews.OrderByDescending(r=>r.Rating).Select(r=>new ReviewDto(r.Id, r.Rating, r.Comment, r.Book!.Title)).ToListAsync();
             return TypedResults.Ok(result);

        } ).WithSummary("get all reviews");

        reviewRoutes.MapPost("/", async Task<Results<NotFound, ProblemHttpResult, Created<ReviewDto>>>(ILogger<Program> logger,BooksDbContext booksDbContext,int bookId, CreateReviewDto dto)=>
        {
            var book = await booksDbContext.Books.FindAsync(bookId);
            if (book == null)
            {
                return TypedResults.NotFound();
            }
            if(dto.Rating>5 || dto.Rating < 1)
            {
                return TypedResults.Problem("Rating should be between 1 and 5",statusCode:400 );
            }
            Review rev = new Review(0, dto.Rating, dto.Comment, bookId);
            booksDbContext.Reviews.Add(rev);
            await booksDbContext.SaveChangesAsync();
            ReviewDto revDto = new ReviewDto(rev.Id,dto.Rating, dto.Comment, book.Title);
            logger.LogInformation("The book review was created for book:{bookId} with rating:{Rating}", bookId, dto.Rating);
            return TypedResults.Created($"/books/{bookId}/reviews/{rev.Id}", revDto);
        }).RequireAuthorization().WithSummary("post book review").ProducesProblem(400);

        reviewRoutes.MapDelete("/{id}", async Task<Results<NoContent, NotFound>>(BooksDbContext booksDbContext, int id, int bookId) =>
        {
             var review = await booksDbContext.Reviews.FindAsync(id);
            if (review == null || review.BookId!=bookId)
            {
                return TypedResults.NotFound();
            }

                booksDbContext.Reviews.Remove(review);
                await booksDbContext.SaveChangesAsync();
                return TypedResults.NoContent();
        }
        ).RequireAuthorization(policy=>policy.RequireRole("Admin")).WithSummary("delete review");
    }
}