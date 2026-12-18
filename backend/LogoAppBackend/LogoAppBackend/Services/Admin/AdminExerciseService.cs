using LogoAppBackend.DTOs.Common;
using LogoAppBackend.DTOs.Exercise;

namespace LogoAppBackend.Services.Admin;

public class AdminExerciseService : IAdminExerciseService {

    public Task CreateExercise(CreateExerciseDto createExerciseDto) {
        throw new NotImplementedException();
    }

    public Task UpdateExercise(long exerciseId, UpdateExerciseDto updateExerciseDto) {
        throw new NotImplementedException();
    }

    public Task<PagedResult<ReadExerciseDto>> GetExercises(
        ExerciseQueryDto exerciseQueryDto) {
        throw new NotImplementedException();
    }

    public Task<ReadExerciseDetailDto> GetExercise(long exerciseId) {
        throw new NotImplementedException();
    }

}