namespace LogoAppBackend.DTOs.SpeechTherapist;

public record SpeechTherapistBaseInfoResponseDto(
    long Id,
    string FirstName,
    string LastName,
    string Email,
    string AccountStatus,
    DateTime JoinDate
);