using LogoAppBackend.DTOs.SpeechTherapist;

using ErrorOr;

namespace LogoAppBackend.Services;

public interface ISpeechTherapistService {

    Task<ErrorOr<ReadSpeechTherapistDetailDto>> GetByIdAsync(long id);
    
    Task<ErrorOr<ReadSpeechTherapistDto>> RegisterAsync(CreateSpeechTherapistDto createDto);
    
    Task<ErrorOr<Updated>> UpdateAsync(long id, UpdateSpeechTherapistDto updateDto);
    
    Task<ErrorOr<Deleted>> DeleteAsync(long id);

}