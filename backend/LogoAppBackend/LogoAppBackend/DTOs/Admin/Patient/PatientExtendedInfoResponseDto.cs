namespace LogoAppBackend.DTOs.Patient;

public record PatientExtendedInfoResponseDto(
    long Id,
    string FirstName,
    string? MiddleName,
    string LastName,
    DateTime DateOfBirth,
    string Email,
    string PhoneNumber,
    string AccountStatus,
    DateTime JoinDate,
    long? SpeechTherapistId,
    string? SpeechTherapistFirstName,
    string? SpeechTherapistLastName
);