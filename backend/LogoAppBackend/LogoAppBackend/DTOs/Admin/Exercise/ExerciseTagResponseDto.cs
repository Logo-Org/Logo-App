using LogoAppBackend.Enums;

namespace LogoAppBackend.DTOs.Exercise;

public record ExerciseTagResponseDto(
    long Id,
    string Name,
    TagCategory TagCategory
);