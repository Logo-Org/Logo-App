namespace LogoAppBackend.DTOs.SpeechTherapist.Address;

public record AddressResponseDto(
    string Street,
    string City,
    string ZipCode,
    string Country
);