using System.ComponentModel.DataAnnotations;

namespace LogoAppBackend.DTOs.Exercise;

public class ExerciseUpdateRequestDto {
    
    [Required(ErrorMessage = "Exercise title is required")]
    [MaxLength(100, ErrorMessage = "Exercise title max 100 characters")]
    public string Title { get; init; } = string.Empty;
    
    [Required(ErrorMessage = "Duration is required")]
    public TimeSpan? Duration { get; init; }

    // TODO: Video upload

    public List<string> StepByStepInstruction { get; init; } = [];

    public List<long> TagIds { get; init; } = [];

}