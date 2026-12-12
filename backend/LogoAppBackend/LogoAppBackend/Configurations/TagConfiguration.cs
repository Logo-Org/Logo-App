using LogoAppBackend.Entities;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LogoAppBackend.Configurations;

public class TagConfiguration : IEntityTypeConfiguration<Tag> {

    public void Configure(EntityTypeBuilder<Tag> builder) {
        builder.Property(tag => tag.Name).HasMaxLength(50);
        builder.Property(tag => tag.Description).HasMaxLength(500);
    }

}