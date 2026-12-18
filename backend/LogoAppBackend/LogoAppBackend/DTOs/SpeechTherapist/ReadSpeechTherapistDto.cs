namespace LogoAppBackend.DTOs.SpeechTherapist;

public record ReadSpeechTherapistDto(
    long Id,
    string FirstName,
    string LastName,
    string Email,
    string AccountStatus,
    DateTime JoinDate
);