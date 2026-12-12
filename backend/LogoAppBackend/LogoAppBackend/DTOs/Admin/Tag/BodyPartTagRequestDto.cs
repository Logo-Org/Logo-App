using System.ComponentModel.DataAnnotations;

using LogoAppBackend.Enums;

namespace LogoAppBackend.DTOs.Admin.Tag;

public class BodyPartTagRequestDto : TagRequestDto {

    [Required(ErrorMessage = "Body part category is required")]
    [EnumDataType(typeof(BodyPartCategory), ErrorMessage = "Invalid body part category")]
    public required BodyPartCategory? BodyPartCategory { get; init; }

}