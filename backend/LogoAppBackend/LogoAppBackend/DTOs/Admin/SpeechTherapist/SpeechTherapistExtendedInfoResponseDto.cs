using LogoAppBackend.DTOs.SpeechTherapist.Address;
using LogoAppBackend.DTOs.SpeechTherapist.Credential;

namespace LogoAppBackend.DTOs.SpeechTherapist;

public record SpeechTherapistExtendedInfoResponseDto(
    long Id,
    string FirstName,
    string? MiddleName,
    string LastName,
    DateOnly DateOfBirth,
    string Email,
    string? PhoneNumber,
    string AccountStatus,
    DateTime JoinDate,
    string? Description,
    List<string> Links,
    AddressResponseDto? Address,
    List<CredentialResponseDto> Credentials
);