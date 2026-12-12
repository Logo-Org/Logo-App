using System.ComponentModel.DataAnnotations;

using LogoAppBackend.Enums;

namespace LogoAppBackend.DTOs.Admin.Tag;

public class TagQueryDto {
    
    [EnumDataType(typeof(TagCategory), ErrorMessage = "Invalid tag category")]
    public TagCategory? Category { get; init; }

}