using LogoAppBackend.DTOs.Common;
using LogoAppBackend.DTOs.Exercise;
using LogoAppBackend.DTOs.Patient;
using LogoAppBackend.DTOs.SpeechTherapist;
using LogoAppBackend.Entities;

namespace LogoAppBackend.Services;

public interface IAdminService {

    // Speech Therapists
    Task ApproveSpeechTherapistDocument(long speechTherapistId);
    Task RejectSpeechTherapistDocument(long speechTherapistId, string message);
    Task ChangeSpeechTherapistAccountStatus(long speechTherapistId, AccountStatus accountStatus);

    Task<PagedResult<SpeechTherapistBaseInfoResponseDto>> GetSpeechTherapists(
        SpeechTherapistsBaseInfoQueryDto speechTherapistsBaseInfoQueryDto
    );

    Task<SpeechTherapistExtendedInfoResponseDto> GetSpeechTherapist(long speechTherapistId);

    // Patients
    Task ChangePatientAccountStatus(long patientId, AccountStatus accountStatus);
    Task<PagedResult<PatientBaseInfoResponseDto>> GetPatients(PatientsBaseInfoQueryDto patientsBaseInfoQueryDto);
    Task<PatientExtendedInfoResponseDto> GetPatient(long patientId);

    // Exercises
    Task AddExercise(NewExerciseRequestDto newExerciseRequestDto);
    Task UpdateExercise(long exerciseId, ExerciseUpdateRequestDto exerciseUpdateRequestDto);
    Task<PagedResult<ExerciseBaseInfoResponseDto>> GetExercises(ExercisesBaseInfoQueryDto exercisesBaseInfoQueryDto);
    Task<ExerciseExtendedResponseDto> GetExercise(long exerciseId);

}