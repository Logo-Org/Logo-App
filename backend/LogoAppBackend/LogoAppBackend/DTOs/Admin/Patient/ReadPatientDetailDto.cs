namespace LogoAppBackend.DTOs.Patient;

public record ReadPatientDetailDto(
    long Id,
    string FirstName,
    string? MiddleName,
    string LastName,
    DateOnly DateOfBirth,
    string Email,
    string PhoneNumber,
    string AccountStatus,
    DateTime JoinDate,
    long? SpeechTherapistId,
    string? SpeechTherapistFirstName,
    string? SpeechTherapistLastName
);