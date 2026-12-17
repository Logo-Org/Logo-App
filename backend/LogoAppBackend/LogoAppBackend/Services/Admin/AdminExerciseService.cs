using LogoAppBackend.DTOs.Common;
using LogoAppBackend.DTOs.Exercise;

namespace LogoAppBackend.Services.Admin;

public class AdminExerciseService : IAdminExerciseService {

    public Task CreateExercise(CreateExerciseRequestDto createExerciseRequestDto) {
        throw new NotImplementedException();
    }

    public Task UpdateExercise(long exerciseId, UpdateExerciseRequestDto updateExerciseRequestDto) {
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