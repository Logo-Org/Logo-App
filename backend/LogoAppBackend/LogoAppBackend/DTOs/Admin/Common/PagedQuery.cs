using System.ComponentModel.DataAnnotations;

namespace LogoAppBackend.DTOs.Common;

public class PagedQuery {

    [Range(1, 10_000, ErrorMessage = "Page must be between 1 and 10000")]
    public int Page { get; init; } = 1;

    [Range(1, 100, ErrorMessage = "Page size must be between 1 and 100")]
    public int PageSize { get; init; } = 20;

}