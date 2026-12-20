using System.ComponentModel.DataAnnotations;

public record CreateWorkoutDto(DateTime Date,[Required][MaxLength(50)] string Name,[Range(1,600)]int DurationMinutes,[MaxLength(500)]string? Notes
);