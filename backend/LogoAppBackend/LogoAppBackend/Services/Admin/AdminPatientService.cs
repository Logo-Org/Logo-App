using LogoAppBackend.DTOs.Common;
using LogoAppBackend.DTOs.Patient;
using LogoAppBackend.Enums;

namespace LogoAppBackend.Services.Admin;

public class AdminPatientService : IAdminPatientService {

    public Task UpdatePatientAccountStatus(long patientId, AccountStatus accountStatus) {
        throw new NotImplementedException();
    }

    public Task<PagedResult<PatientBaseInfoResponseDto>>
        GetPatients(PatientsBaseInfoQueryDto patientsBaseInfoQueryDto) {
        throw new NotImplementedException();
    }

    public Task<PatientExtendedInfoResponseDto> GetPatient(long patientId) {
        throw new NotImplementedException();
    }

}