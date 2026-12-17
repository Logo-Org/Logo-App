using LogoAppBackend.Entities;
using LogoAppBackend.Entities.Users;

using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace LogoAppBackend.Data;

public class AppDbContext : IdentityDbContext<AppUser, IdentityRole<long>, long> {

    protected AppDbContext() { }

    public AppDbContext(DbContextOptions options) : base(options) { }

    public DbSet<Admin> Admin { get; set; }
    public DbSet<SpeechTherapist> SpeechTherapist { get; set; }
    public DbSet<Patient> Patient { get; set; }
    public DbSet<Credential> Credential { get; set; }
    public DbSet<TherapyPlan> TherapyPlan { get; set; }
    public DbSet<TherapyTask> TherapyTasks { get; set; }
    public DbSet<Exercise> Exercise { get; set; }
    public DbSet<Session> Session { get; set; }
    public DbSet<Issue> Issue { get; set; }
    public DbSet<Tag> Tag { get; set; }
    public DbSet<Disorder> Disorder { get; set; }
    public DbSet<BodyPart> BodyPart { get; set; }
    public DbSet<SpeechSound> SpeechSound { get; set; }

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder) {
        configurationBuilder.Properties<Enum>().HaveConversion<string>().HaveMaxLength(50);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder) {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        
        // The roles are defined here
        modelBuilder
            .Entity<IdentityRole<long>>()
            .HasData(
                new IdentityRole<long> {
                    Id = Auth.Roles.AdminId,
                    Name = Auth.Roles.Admin,
                    NormalizedName = Auth.Roles.Admin.ToUpperInvariant(),
                    ConcurrencyStamp = "79e316ca-47c8-411b-8412-13941473192b"
                },
                new IdentityRole<long> {
                    Id = Auth.Roles.SpeechTherapistId,
                    Name = Auth.Roles.SpeechTherapist,
                    NormalizedName = Auth.Roles.SpeechTherapist.ToUpperInvariant(),
                    ConcurrencyStamp = "03f593b9-9a3c-49cc-b79e-6e9869068e27"
                },
                new IdentityRole<long> {
                    Id = Auth.Roles.PatientId,
                    Name = Auth.Roles.Patient,
                    NormalizedName = Auth.Roles.Patient.ToUpperInvariant(),
                    ConcurrencyStamp = "c9bec694-4e31-4779-8c21-e2670ea86da4"
                }
            );
    }

}