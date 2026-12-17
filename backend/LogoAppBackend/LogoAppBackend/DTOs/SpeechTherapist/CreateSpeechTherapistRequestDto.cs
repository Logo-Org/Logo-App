using System.ComponentModel.DataAnnotations;

namespace LogoAppBackend.DTOs.SpeechTherapist;

public class CreateSpeechTherapistRequestDto : IValidatableObject {

    private const int MaxAge = 120;

    [Required(ErrorMessage = "First name is required")]
    [MaxLength(50, ErrorMessage = "First name max 50 characters")]
    public string FirstName { get; init; } = string.Empty;

    [MaxLength(50, ErrorMessage = "Middle name max 50 characters")]
    public string? MiddleName { get; init; }

    [Required(ErrorMessage = "Last name is required")]
    [MaxLength(100, ErrorMessage = "Last name max 100 characters")]
    public string LastName { get; init; } = string.Empty;

    [Required(ErrorMessage = "Date of birth is required")]
    public DateOnly? DateOfBirth { get; init; }

    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Invalid email address")]
    [MaxLength(256, ErrorMessage = "Email max 256 characters")]
    public string Email { get; init; } = string.Empty;

    [Required(ErrorMessage = "Password is required")]
    public string Password { get; init; } = string.Empty;

    [Phone(ErrorMessage = "Invalid phone number")]
    [MaxLength(20, ErrorMessage = "Phone number max 20 characters")]
    public string? PhoneNumber { get; init; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext) {
        if (DateOfBirth == null) {
            yield break;
        }

        DateOnly dateOfBirth = DateOfBirth.Value;
        DateOnly today = DateOnly.FromDateTime(DateTime.Today);

        if (dateOfBirth > today || dateOfBirth < today.AddYears(-MaxAge)) {
            yield return new ValidationResult(
                "Invalid date of birth",
                [nameof(DateOfBirth)]
            );
        }
    }

}
