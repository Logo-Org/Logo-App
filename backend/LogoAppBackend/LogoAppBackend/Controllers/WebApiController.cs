using ErrorOr;

using Microsoft.AspNetCore.Mvc;

namespace LogoAppBackend.Controllers;

/// <summary>
/// Base class for API controllers that call services returning <see cref="ErrorOr{TValue}"/>.
/// </summary>
/// <remarks>
/// Services report expected failures (not found, email taken, validation rules) as <see cref="Error"/>
/// values instead of throwing exceptions. Controllers deriving from this class turn those errors into
/// HTTP responses in one consistent way, so each action only has to pass the error on:
/// <code>
/// if (result.IsError) {
///     return Problem(result.FirstError);
/// }
/// </code>
/// Unhandled exceptions (bugs, database outages) are not covered here and still end up as 500 responses.
/// </remarks>
public class WebApiController : ControllerBase {

    /// <summary>
    /// Converts an ErrorOr <see cref="Error"/> into a <see cref="ProblemDetails"/> response
    /// whose status code matches the error's <see cref="ErrorType"/>.
    /// </summary>
    /// <remarks>
    /// Mapping: <c>Validation</c> → 400, <c>NotFound</c> → 404, <c>Conflict</c> → 409,
    /// <c>Unauthorized</c> → 401, <c>Forbidden</c> → 403, anything else → 500.
    /// The error's description is returned in the <c>detail</c> field.
    /// </remarks>
    /// <param name="error">The error returned by a service.</param>
    /// <returns>A ProblemDetails result with the matching status code.</returns>
    protected ActionResult Problem(Error error) {
        var statusCode = error.Type switch {
            ErrorType.Validation => StatusCodes.Status400BadRequest,
            ErrorType.NotFound => StatusCodes.Status404NotFound,
            ErrorType.Conflict => StatusCodes.Status409Conflict,
            ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
            ErrorType.Forbidden => StatusCodes.Status403Forbidden,
            ErrorType.Failure => StatusCodes.Status500InternalServerError,
            ErrorType.Unexpected => StatusCodes.Status500InternalServerError,
            _ => StatusCodes.Status500InternalServerError
        };

        return Problem(
            detail: error.Description,
            statusCode: statusCode);
    }

}