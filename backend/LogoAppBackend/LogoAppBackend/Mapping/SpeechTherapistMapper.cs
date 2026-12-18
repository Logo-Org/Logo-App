using LogoAppBackend.DTOs.Admin.SpeechTherapist;
using LogoAppBackend.DTOs.SpeechTherapist;
using LogoAppBackend.Entities.Users;

using Riok.Mapperly.Abstractions;

namespace LogoAppBackend.Mapping;

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class SpeechTherapistMapper {

    public partial ReadSpeechTherapistDto ToReadDto(SpeechTherapist therapist);
    
    public partial ReadSpeechTherapistDetailDto ToReadDetailDto(SpeechTherapist therapist);

    [MapperRequiredMapping(RequiredMappingStrategy.Source)]
    [MapperIgnoreSource(nameof(CreateSpeechTherapistDto.Password))]
    public partial SpeechTherapist ToEntity(CreateSpeechTherapistDto source);

    [MapperRequiredMapping(RequiredMappingStrategy.Source)]
    public partial void UpdateEntity(UpdateSpeechTherapistDto source,  SpeechTherapist target);
}