using System.ComponentModel.DataAnnotations;

using LogoAppBackend.Enums;

namespace LogoAppBackend.DTOs.Admin.Tag;

public class DisorderTagRequestDto : TagRequestDto {

    [Required(ErrorMessage = "Disorder category is required")]
    [EnumDataType(typeof(DisorderCategory), ErrorMessage = "Invalid disorder category")]
    public required DisorderCategory? DisorderCategory { get; init; }

}