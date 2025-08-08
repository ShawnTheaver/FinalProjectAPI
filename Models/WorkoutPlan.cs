namespace FinalProjectAPI.Models;

public class WorkoutPlan
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty; // Strength, Cardio, Mobility
    public int DurationMinutes { get; set; }
    public string DifficultyLevel { get; set; } = string.Empty; // Easy/Medium/Hard
}
