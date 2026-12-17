using LogoAppBackend.DTOs.Common;
using LogoAppBackend.DTOs.Exercise;

namespace LogoAppBackend.Services.Admin;

public interface IAdminExerciseService {

    Task CreateExercise(CreateExerciseRequestDto createExerciseRequestDto);
    Task UpdateExercise(long exerciseId, UpdateExerciseRequestDto updateExerciseRequestDto);
    Task<PagedResult<ExerciseBaseInfoResponseDto>> GetExercises(ExercisesBaseInfoQueryDto exercisesBaseInfoQueryDto);
    Task<ExerciseExtendedResponseDto> GetExercise(long exerciseId);

}