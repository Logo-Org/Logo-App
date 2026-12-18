using LogoAppBackend.Enums;

namespace LogoAppBackend.DTOs.Exercise;

public record ReadExerciseTagDto(
    long Id,
    string Name,
    TagCategory TagCategory
);