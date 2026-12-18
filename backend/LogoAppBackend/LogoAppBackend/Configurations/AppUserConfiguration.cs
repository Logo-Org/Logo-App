using LogoAppBackend.Entities.Users;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LogoAppBackend.Configurations;

public class AppUserConfiguration : IEntityTypeConfiguration<AppUser> {

    public void Configure(EntityTypeBuilder<AppUser> builder) {
        builder.ToTable("Users");
        builder.Property(user => user.FirstName).HasMaxLength(50);
        builder.Property(user => user.MiddleName)
            .IsRequired(false)
            .HasMaxLength(50);
        builder.Property(user => user.LastName).HasMaxLength(100);
        builder.Ignore(user => user.Age);
        builder.Property(user => user.PhoneNumber).HasMaxLength(20);
        builder.Property(user => user.Photo).IsRequired(false);
        builder.Property(user => user.Email).IsRequired(true);
    }

}
