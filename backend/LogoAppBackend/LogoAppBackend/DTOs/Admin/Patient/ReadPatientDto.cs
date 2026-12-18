namespace LogoAppBackend.DTOs.Patient;

public record ReadPatientDto(
    long Id,
    string FirstName,
    string LastName,
    string Email,
    string AccountStatus,
    DateTime JoinDate,
    long? SpeechTherapistId,
    string? SpeechTherapistLastName
);