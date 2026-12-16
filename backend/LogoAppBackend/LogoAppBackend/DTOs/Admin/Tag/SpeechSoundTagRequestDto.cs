using System.ComponentModel.DataAnnotations;

using LogoAppBackend.Enums;

namespace LogoAppBackend.DTOs.Admin.Tag;

public class SpeechSoundTagRequestDto : TagRequestDto {

    [Required(ErrorMessage = "Speech sound category is required")]
    [EnumDataType(typeof(SpeechSoundCategory), ErrorMessage = "Invalid speech sound category")]
    public required SpeechSoundCategory? SpeechSoundCategory { get; init; }

}