using LogoAppBackend.Enums;

namespace LogoAppBackend.DTOs.Admin.Tag;

public record ReadTagDto(
    long Id,
    string Name,
    string Description,
    TagCategory TagCategory,
    string TagCategoryValue
);