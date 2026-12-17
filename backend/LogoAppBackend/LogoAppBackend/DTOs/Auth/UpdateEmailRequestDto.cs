using System.ComponentModel.DataAnnotations;

namespace LogoAppBackend.DTOs.Auth;

public class UpdateEmailRequestDto {

    [Required(ErrorMessage = "New email is required")]
    [EmailAddress(ErrorMessage = "Invalid email address")]
    [MaxLength(256, ErrorMessage = "Email max 256 characters")]
    public string NewEmail { get; init; } = string.Empty;

    [Required(ErrorMessage = "Current password is required")]
    public string CurrentPassword { get; init; } = string.Empty;

}
