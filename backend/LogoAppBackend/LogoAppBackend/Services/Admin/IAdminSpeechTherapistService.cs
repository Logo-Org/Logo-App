using LogoAppBackend.DTOs.Admin.SpeechTherapist;
using LogoAppBackend.DTOs.Common;
using LogoAppBackend.DTOs.SpeechTherapist;
using LogoAppBackend.Enums;

namespace LogoAppBackend.Services.Admin;

public interface IAdminSpeechTherapistService {

    Task ApproveSpeechTherapistCredential(long credentialId);
    Task RejectSpeechTherapistCredential(long credentialId, string message);
    Task UpdateSpeechTherapistAccountStatus(long speechTherapistId, AccountStatus accountStatus);

    Task<PagedResult<SpeechTherapistBaseInfoResponseDto>> GetSpeechTherapists(
        SpeechTherapistsBaseInfoQueryDto speechTherapistsBaseInfoQueryDto
    );

    Task<SpeechTherapistExtendedInfoResponseDto> GetSpeechTherapist(long speechTherapistId);

}