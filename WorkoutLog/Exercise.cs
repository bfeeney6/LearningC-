using System.ComponentModel.DataAnnotations;

public class Exercise
{

    public int Id{get;set;}
    [Required]
[MaxLength(50)]
    public string Name{get;set;}="";
    public int Sets{get;set;}
    public int Reps{get;set;}
    public double WeightKg{get;set;}

    public int WorkoutId{get;set;}
    public Workout Workout{get;set;}=null!;
}
