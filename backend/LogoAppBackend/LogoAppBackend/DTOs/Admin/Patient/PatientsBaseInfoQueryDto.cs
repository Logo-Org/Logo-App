using System.ComponentModel.DataAnnotations;

using LogoAppBackend.DTOs.Common;
using LogoAppBackend.Entities;

namespace LogoAppBackend.DTOs.Patient;

public class PatientsBaseInfoQueryDto : PagedQuery {

    [EnumDataType(typeof(AccountStatus), ErrorMessage = "Invalid account status.")]
    public AccountStatus? AccountStatus { get; init; }

    [Range(1, long.MaxValue, ErrorMessage = "Invalid speech therapist ID.")]
    public long? SpeechTherapistId { get; init; }

}