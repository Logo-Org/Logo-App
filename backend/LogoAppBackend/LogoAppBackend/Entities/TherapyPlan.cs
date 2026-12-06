namespace LogoAppBackend.Entities;

public class TherapyPlan {

    public long Id { get; set; }
    public string GoalDescription { get; set; } = string.Empty;
    public DateTime StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public long PatientId { get; set; }
    public required Patient Patient { get; set; }
    public ICollection<TherapyTask> TherapyTasks { get; set; } = [];
    public ICollection<Disorder> Disorders { get; set; } = [];
    public ICollection<TherapyStage> TherapyStages { get; set; } = [];
    public long AuthorId { get; set; }
    public required SpeechTherapist Author { get; set; }
}