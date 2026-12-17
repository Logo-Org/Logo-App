using LogoAppBackend.DTOs.Admin.SpeechTherapist;
using LogoAppBackend.DTOs.SpeechTherapist;
using LogoAppBackend.Entities.Users;

using Riok.Mapperly.Abstractions;

namespace LogoAppBackend.Mapping;

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class SpeechTherapistMapper {

    public partial SpeechTherapistBaseInfoResponseDto ToBaseInfoDto(SpeechTherapist therapist);
    
    public partial SpeechTherapistExtendedInfoResponseDto ToExtendedInfoResponseDto(SpeechTherapist therapist);

    [MapperRequiredMapping(RequiredMappingStrategy.Source)]
    [MapperIgnoreSource(nameof(CreateSpeechTherapistRequestDto.Password))]
    public partial SpeechTherapist ToEntity(CreateSpeechTherapistRequestDto source);

    [MapperRequiredMapping(RequiredMappingStrategy.Source)]
    public partial void UpdateEntity(UpdateSpeechTherapistRequestDto source,  SpeechTherapist target);
}