namespace LogoAppBackend.DTOs.Exercise;

public record ExerciseBaseInfoResponseDto(
    long Id,
    string Title,
    TimeSpan Duration
);