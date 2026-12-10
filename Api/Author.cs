using System.ComponentModel.DataAnnotations;

public class Author
{
    public int Id{get;set;}
    [Required][MaxLength(200)]public required string Name{get;set;}
    public List<Book>Books{get;set;}=new List<Book>();

}