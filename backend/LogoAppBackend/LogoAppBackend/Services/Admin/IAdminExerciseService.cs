using LogoAppBackend.DTOs.Common;
using LogoAppBackend.DTOs.Exercise;

namespace LogoAppBackend.Services.Admin;

public interface IAdminExerciseService {

    Task CreateExercise(NewExerciseRequestDto newExerciseRequestDto);
    Task UpdateExercise(long exerciseId, ExerciseUpdateRequestDto exerciseUpdateRequestDto);
    Task<PagedResult<ExerciseBaseInfoResponseDto>> GetExercises(ExercisesBaseInfoQueryDto exercisesBaseInfoQueryDto);
    Task<ExerciseExtendedResponseDto> GetExercise(long exerciseId);

}