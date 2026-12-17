using System.ComponentModel.DataAnnotations;

using LogoAppBackend.Enums;

namespace LogoAppBackend.DTOs.SpeechTherapist.Credential;

public class CreateCredentialRequestDto {

    [Required(ErrorMessage = "License number is required")]
    [MaxLength(100, ErrorMessage = "License number max 100 characters")]
    public string LicenseNumber { get; init; } = string.Empty;

    [Required(ErrorMessage = "Document type is required")]
    [EnumDataType(typeof(DocumentType), ErrorMessage = "Invalid document type")]
    public DocumentType? DocumentType { get; init; }

    [Required(ErrorMessage = "Document file is required")]
    public IFormFile? Document { get; init; }

}
