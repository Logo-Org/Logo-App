using LogoAppBackend.DTOs.Common;
using LogoAppBackend.DTOs.Patient;
using LogoAppBackend.Enums;

namespace LogoAppBackend.Services.Admin;

public interface IAdminPatientService {

    Task UpdatePatientAccountStatus(long patientId, AccountStatus accountStatus);
    Task<PagedResult<ReadPatientDto>> GetPatients(PatientQueryDto patientQueryDto);
    Task<ReadPatientDetailDto> GetPatient(long patientId);

}