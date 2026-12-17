using LogoAppBackend.Enums;

using Microsoft.AspNetCore.Identity;

namespace LogoAppBackend.Entities.Users;

public abstract class AppUser : IdentityUser<long> {

    public string FirstName { get; set; } = string.Empty;

    public string? MiddleName { get; set; }

    public string LastName { get; set; } = string.Empty;

    public DateTime DateOfBirth { get; set; }

    public int Age => DateTime.Today.Year - DateOfBirth.Year;

    public byte[]? Photo { get; set; }

    public AccountStatus AccountStatus { get; set; }

    public DateTime JoinDate { get; set; }

}
