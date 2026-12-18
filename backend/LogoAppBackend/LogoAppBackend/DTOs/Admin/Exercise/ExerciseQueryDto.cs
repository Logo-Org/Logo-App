using LogoAppBackend.DTOs.Common;

namespace LogoAppBackend.DTOs.Exercise;

public class ExerciseQueryDto : PagedQuery {

    public List<long> TagIds { get; init; } = [];

}