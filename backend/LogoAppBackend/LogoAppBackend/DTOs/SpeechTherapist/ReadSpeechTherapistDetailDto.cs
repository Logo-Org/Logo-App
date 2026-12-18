using LogoAppBackend.DTOs.SpeechTherapist.Address;
using LogoAppBackend.DTOs.SpeechTherapist.Credential;

namespace LogoAppBackend.DTOs.SpeechTherapist;

public record ReadSpeechTherapistDetailDto(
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
    ReadAddressDto? Address,
    List<ReadCredentialDto> Credentials
);