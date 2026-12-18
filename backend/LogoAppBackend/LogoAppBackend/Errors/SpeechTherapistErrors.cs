using ErrorOr;

using LogoAppBackend.DTOs.SpeechTherapist;

using Microsoft.AspNetCore.Identity;

namespace LogoAppBackend.Errors;

public static class SpeechTherapistErrors {

    public static readonly Error EmailTaken = Error.Conflict(
        code: "SpeechTherapist.EmailTaken",
        description: "An account with this email already exists."
    );

    public static readonly Error Underage = Error.Validation(
        code: nameof(CreateSpeechTherapistDto.DateOfBirth),
        description: "Speech therapist must be at least 18 years old."
    );

    public static readonly Error RoleAssignmentFailed = Error.Unexpected(
        code: "SpeechTherapist.RoleAssignmentFailed",
        description: "Failed to assign the speech therapist role."
    );

    public static Error IdentityValidation(IdentityError error) => Error.Validation(
        code: error.Code,
        description: error.Description
    );

}
