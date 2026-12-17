namespace LogoAppBackend.DTOs.Admin.SpeechTherapist;

public record SpeechTherapistBaseInfoResponseDto(
    long Id,
    string FirstName,
    string LastName,
    string Email,
    string AccountStatus,
    DateTime JoinDate
);