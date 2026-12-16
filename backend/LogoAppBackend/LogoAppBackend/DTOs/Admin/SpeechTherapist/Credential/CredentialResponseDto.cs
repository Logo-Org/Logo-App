namespace LogoAppBackend.DTOs.SpeechTherapist.Credential;

public record CredentialResponseDto(
    long Id,
    string DocumentType,
    string DocumentStatus,
    string LicenseNumber,
    string? RejectMessage
);