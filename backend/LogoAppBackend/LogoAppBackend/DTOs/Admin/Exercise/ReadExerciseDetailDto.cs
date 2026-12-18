namespace LogoAppBackend.DTOs.Exercise;

public record ReadExerciseDetailDto(
    long Id,
    string Title,
    TimeSpan Duration,
    List<string> StepByStepInstruction,
    bool HasVideoInstruction,
    List<ReadExerciseTagDto> Tags
);