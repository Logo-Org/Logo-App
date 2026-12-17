using System.ComponentModel.DataAnnotations;

namespace LogoAppBackend.DTOs.Auth;

public class UpdatePasswordRequestDto {

    [Required(ErrorMessage = "Current password is required")]
    public string CurrentPassword { get; init; } = string.Empty;

    [Required(ErrorMessage = "New password is required")]
    public string NewPassword { get; init; } = string.Empty;

}
