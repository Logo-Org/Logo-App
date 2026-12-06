namespace LogoAppBackend.DTOs.Exercise;

public record ExerciseExtendedResponseDto(
    long Id,
    string Title,
    TimeSpan Duration,
    List<string> StepByStepInstruction,
    bool HasVideoInstruction,
    List<TagResponseDto> Tags,
    long? AdminId
);