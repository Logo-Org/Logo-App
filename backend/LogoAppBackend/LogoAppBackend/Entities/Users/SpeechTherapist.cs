namespace LogoAppBackend.Entities.Users;

public class SpeechTherapist : AppUser {

    public string Description { get; set; } = string.Empty;

    public List<string> Links { get; set; } = [];
    public Address? Address { get; set; }
    public long PatientId { get; set; }
    public ICollection<Patient>? Patients { get; set; } = [];
    public ICollection<Credential> Credentials { get; set; } = [];
    public ICollection<TherapyPlan> AuthoredPlans { get; set; } = [];

}