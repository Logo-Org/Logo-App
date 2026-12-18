using LogoAppBackend.DTOs.SpeechTherapist;
using LogoAppBackend.Services;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LogoAppBackend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SpeechTherapistController(
    ISpeechTherapistService speechTherapistService
) : WebApiController {

    [HttpPost]
    public async Task<ActionResult<ReadSpeechTherapistDto>> Create(CreateSpeechTherapistDto createDto) {
        var result = await speechTherapistService.RegisterAsync(createDto);

        if (result.IsError)
        {
            return Problem(result.FirstError);
        }

        // return CreatedAtAction(
        //     nameof(GetById),
        //     new { id = result.Value.Id },
        //     result.Value);
        return StatusCode(StatusCodes.Status201Created, result.Value);
    }

}