namespace LogoAppBackend.DTOs.SpeechTherapist.Address;

public record ReadAddressDto(
    string Street,
    string City,
    string ZipCode,
    string Country
);