using System.ComponentModel.DataAnnotations;

using LogoAppBackend.DTOs.Common;
using LogoAppBackend.Entities;

namespace LogoAppBackend.DTOs.SpeechTherapist;

public class SpeechTherapistsBaseInfoQueryDto : PagedQuery {

    [EnumDataType(typeof(AccountStatus), ErrorMessage = "Invalid account status")]
    public AccountStatus? AccountStatus { get; init; }

    [EnumDataType(typeof(DocumentStatus), ErrorMessage = "Invalid document status")]
    public DocumentStatus? DocumentStatus { get; init; }

}