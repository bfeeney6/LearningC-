using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
[Index("Date")]
public class Workout
{
    public int Id{get;set;}
    public DateTime Date{get;set;}
[Required]
[MaxLength(50)]
    public string Name{get;set;}="";

    public int DurationMinutes{get;set;}
    public string? Notes{get;set;}
    public List<Exercise>Exercises{get;set;}=new List<Exercise>();
    public Workout(DateTime date, string name, int durationMinutes, string? notes)
    {
        Date = date;
        Name = name;
        DurationMinutes=durationMinutes ;
        Notes = notes;
    }
}

