public static class AuthorEndpoints
{
    public static void MapAuthorEndpoints(this IEndpointRouteBuilder app)
    {
        var authorRoutes = app.MapGroup("/authors").WithTags("Authors");
        authorRoutes.MapPost("/", async (CreateAuthorDto authorDto, BooksDbContext booksDbContext)=>
{
        Author auth = new Author{Name= authorDto.Name };
        booksDbContext.Authors.Add(auth);
        await booksDbContext.SaveChangesAsync();
        AuthorDto dto = new AuthorDto(auth.Id, auth.Name);
        return TypedResults.Created($"/authors/{dto.Id}", dto);
});
    }
}