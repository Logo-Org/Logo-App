using LogoAppBackend.Enums;

namespace LogoAppBackend.Entities.Users;

public class Credential {

    public long Id { get; set; }
    public string? RejectMessage { get; set; } = string.Empty;
    public string LicenseNumber { get; set; } = string.Empty;
    public required DocumentStatus DocumentStatus { get; set; }
    public required DocumentType DocumentType { get; set; }
    public required byte[] Document { get; set; }
    public required SpeechTherapist SpeechTherapist { get; set; }

}