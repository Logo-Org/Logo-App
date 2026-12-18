using ErrorOr;

using LogoAppBackend.Auth;
using LogoAppBackend.Data;
using LogoAppBackend.DTOs.SpeechTherapist;
using LogoAppBackend.Entities.Users;
using LogoAppBackend.Enums;
using LogoAppBackend.Errors;
using LogoAppBackend.Mapping;

using Microsoft.AspNetCore.Identity;

namespace LogoAppBackend.Services;

public class SpeechTherapistService(
    UserManager<AppUser> userManager,
    AppDbContext dbContext,
    SpeechTherapistMapper mapper,
    TimeProvider timeProvider
) : ISpeechTherapistService {

    private const int MinimumAge = 18;

    public Task<ErrorOr<ReadSpeechTherapistDetailDto>> GetByIdAsync(long id) {
        throw new NotImplementedException();
    }

    public async Task<ErrorOr<ReadSpeechTherapistDto>> RegisterAsync(CreateSpeechTherapistDto createDto) {
        var newTherapist = mapper.ToEntity(createDto);
        newTherapist.AccountStatus = AccountStatus.Pending;
        newTherapist.JoinDate = timeProvider.GetUtcNow().UtcDateTime;

        if (IsUnderage(newTherapist)) {
            return SpeechTherapistErrors.Underage;
        }

        // CreateAsync and AddToRoleAsync each call SaveChanges on their own,
        // so they are wrapped in one transaction to avoid leaving a user without a role.
        // "await using" disposes the transaction asynchronously when the method exits:
        // if CommitAsync was not reached (any early return or exception), disposing rolls it back.
        await using var transaction = await dbContext.Database.BeginTransactionAsync();

        var result = await userManager.CreateAsync(newTherapist, createDto.Password);
        if (!result.Succeeded) {
            if (result.Errors.Any(e => e.Code is "DuplicateEmail" or "DuplicateUserName")) {
                return SpeechTherapistErrors.EmailTaken;
            }

            return AuthenticationErrors.RegistrationFailed(
                result.Errors.First().Description);
            // return result.Errors.Select(SpeechTherapistErrors.IdentityValidation).ToList();
        }

        var roleResult = await userManager.AddToRoleAsync(newTherapist, Roles.SpeechTherapist);
        if (!roleResult.Succeeded) {
            return SpeechTherapistErrors.RoleAssignmentFailed;
        }

        await transaction.CommitAsync();

        return mapper.ToReadDto(newTherapist);
    }

    public Task<ErrorOr<Updated>> UpdateAsync(long id, UpdateSpeechTherapistDto updateDto) {
        throw new NotImplementedException();
    }

    public Task<ErrorOr<Deleted>> DeleteAsync(long id) {
        throw new NotImplementedException();
    }

    private bool IsUnderage(SpeechTherapist therapist) {
        DateOnly today = DateOnly.FromDateTime(timeProvider.GetLocalNow().DateTime);
        return therapist.DateOfBirth.AddYears(MinimumAge) > today;
    }

}