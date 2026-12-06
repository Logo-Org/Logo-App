using LogoAppBackend.Data;
using LogoAppBackend.DTOs.Common;
using LogoAppBackend.DTOs.Exercise;
using LogoAppBackend.DTOs.Patient;
using LogoAppBackend.DTOs.SpeechTherapist;
using LogoAppBackend.Entities;

namespace LogoAppBackend.Services;

public class AdminService : IAdminService {

    private readonly AppDbContext _context;

    public AdminService(AppDbContext context) {
        _context = context;
    }

    public Task ApproveSpeechTherapistDocument(long speechTherapistId) {
        throw new NotImplementedException();
    }

    public Task RejectSpeechTherapistDocument(long speechTherapistId, string message) {
        throw new NotImplementedException();
    }

    public Task ChangeSpeechTherapistAccountStatus(long speechTherapistId, AccountStatus accountStatus) {
        throw new NotImplementedException();
    }

    public Task<PagedResult<SpeechTherapistBaseInfoResponseDto>> GetSpeechTherapists(
        SpeechTherapistsBaseInfoQueryDto speechTherapistsBaseInfoQueryDto) {
        throw new NotImplementedException();
    }

    public Task<SpeechTherapistExtendedInfoResponseDto> GetSpeechTherapist(long speechTherapistId) {
        throw new NotImplementedException();
    }

    public Task ChangePatientAccountStatus(long patientId, AccountStatus accountStatus) {
        throw new NotImplementedException();
    }

    public Task<PagedResult<PatientBaseInfoResponseDto>>
        GetPatients(PatientsBaseInfoQueryDto patientsBaseInfoQueryDto) {
        throw new NotImplementedException();
    }

    public Task<PatientExtendedInfoResponseDto> GetPatient(long patientId) {
        throw new NotImplementedException();
    }

    public Task AddExercise(NewExerciseRequestDto newExerciseRequestDto) {
        throw new NotImplementedException();
    }

    public Task UpdateExercise(long exerciseId, ExerciseUpdateRequestDto exerciseUpdateRequestDto) {
        throw new NotImplementedException();
    }

    public Task<PagedResult<ExerciseBaseInfoResponseDto>> GetExercises(
        ExercisesBaseInfoQueryDto exercisesBaseInfoQueryDto) {
        throw new NotImplementedException();
    }

    public Task<ExerciseExtendedResponseDto> GetExercise(long exerciseId) {
        throw new NotImplementedException();
    }

}