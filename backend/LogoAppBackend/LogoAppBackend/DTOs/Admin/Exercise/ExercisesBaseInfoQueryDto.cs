using LogoAppBackend.DTOs.Common;

namespace LogoAppBackend.DTOs.Exercise;

public class ExercisesBaseInfoQueryDto : PagedQuery {

    public List<long> TagIds { get; init; } = [];

}