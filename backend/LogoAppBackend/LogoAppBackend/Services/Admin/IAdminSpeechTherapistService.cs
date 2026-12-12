using LogoAppBackend.DTOs.Common;
using LogoAppBackend.DTOs.SpeechTherapist;
using LogoAppBackend.Enums;

namespace LogoAppBackend.Services.Admin;

public interface IAdminSpeechTherapistService {

    Task ApproveSpeechTherapistDocument(long speechTherapistId);
    Task RejectSpeechTherapistDocument(long speechTherapistId, string message);
    Task ChangeSpeechTherapistAccountStatus(long speechTherapistId, AccountStatus accountStatus);

    Task<PagedResult<SpeechTherapistBaseInfoResponseDto>> GetSpeechTherapists(
        SpeechTherapistsBaseInfoQueryDto speechTherapistsBaseInfoQueryDto
    );

    Task<SpeechTherapistExtendedInfoResponseDto> GetSpeechTherapist(long speechTherapistId);

}