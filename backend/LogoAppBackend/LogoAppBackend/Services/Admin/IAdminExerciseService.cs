using LogoAppBackend.DTOs.Common;
using LogoAppBackend.DTOs.Exercise;

namespace LogoAppBackend.Services.Admin;

public interface IAdminExerciseService {

    Task CreateExercise(CreateExerciseDto createExerciseDto);
    Task UpdateExercise(long exerciseId, UpdateExerciseDto updateExerciseDto);
    Task<PagedResult<ReadExerciseDto>> GetExercises(ExerciseQueryDto exerciseQueryDto);
    Task<ReadExerciseDetailDto> GetExercise(long exerciseId);

}