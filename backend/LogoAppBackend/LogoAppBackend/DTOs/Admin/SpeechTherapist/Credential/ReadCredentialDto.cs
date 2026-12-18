namespace LogoAppBackend.DTOs.SpeechTherapist.Credential;

public record ReadCredentialDto(
    long Id,
    string DocumentType,
    string DocumentStatus,
    string LicenseNumber,
    string? RejectMessage
);