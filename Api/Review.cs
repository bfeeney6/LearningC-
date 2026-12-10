using System.ComponentModel.DataAnnotations;


public class Review
{
    public int Id{get;set;}

    public int Rating{get;set;}

[MaxLength(500)]
    public string Comment{get;set;}

[Required]
    public int BookId{get;set;}

    public Book? Book{get;set;}

    public Review(int id, int rating, string comment, int bookId)
    {
        Id =id;
        Rating = rating;
        Comment = comment;
        BookId=bookId;
    }
}