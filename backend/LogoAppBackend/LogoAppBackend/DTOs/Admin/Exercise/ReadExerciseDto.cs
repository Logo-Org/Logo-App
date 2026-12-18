namespace LogoAppBackend.DTOs.Exercise;

public record ReadExerciseDto(
    long Id,
    string Title,
    TimeSpan Duration
);