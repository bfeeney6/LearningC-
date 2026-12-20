using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;

public record CreateExerciseDto( [Required][MaxLength(50)]string Name,[Range(1,20)]int Sets, [Range(1,100)]int Reps,[Range(0,500)]double WeightKg);