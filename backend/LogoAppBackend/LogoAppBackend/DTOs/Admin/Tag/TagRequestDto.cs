using System.ComponentModel.DataAnnotations;

namespace LogoAppBackend.DTOs.Admin.Tag;

public abstract class TagRequestDto {
    
    [Required(ErrorMessage = "Tag name is required")]
    [MaxLength(50, ErrorMessage = "Tag name is max 50 characters")]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500, ErrorMessage = "Tag description is max 500 characters")]
    public string Description { get; set; } = string.Empty;

}