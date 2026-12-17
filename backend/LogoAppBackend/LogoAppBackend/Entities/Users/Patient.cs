namespace LogoAppBackend.Entities.Users;

public class Patient : AppUser {

    public long? SpeechTherapistId { get; set; }
    public SpeechTherapist? SpeechTherapist { get; set; }
    public ICollection<TherapyPlan> TherapyPlans { get; set; } = [];

}