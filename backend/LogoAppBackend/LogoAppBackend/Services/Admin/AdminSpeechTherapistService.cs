using LogoAppBackend.DTOs.Admin.SpeechTherapist;
using LogoAppBackend.DTOs.Common;
using LogoAppBackend.DTOs.SpeechTherapist;
using LogoAppBackend.Enums;

namespace LogoAppBackend.Services.Admin;

public class AdminSpeechTherapistService : IAdminSpeechTherapistService {

    public Task ApproveSpeechTherapistCredential(long speechTherapistId) {
        throw new NotImplementedException();
    }

    public Task RejectSpeechTherapistCredential(long speechTherapistId, string message) {
        throw new NotImplementedException();
    }

    public Task UpdateSpeechTherapistAccountStatus(long speechTherapistId, AccountStatus accountStatus) {
        throw new NotImplementedException();
    }

    public Task<PagedResult<SpeechTherapistBaseInfoResponseDto>> GetSpeechTherapists(
        SpeechTherapistsBaseInfoQueryDto speechTherapistsBaseInfoQueryDto) {
        throw new NotImplementedException();
    }

    public Task<SpeechTherapistExtendedInfoResponseDto> GetSpeechTherapist(long speechTherapistId) {
        throw new NotImplementedException();
    }

}