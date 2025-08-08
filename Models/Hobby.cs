namespace FinalProjectAPI.Models;

public class Hobby
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int TimeSpentWeeklyHours { get; set; }
    public int EnjoymentLevel1to10 { get; set; }
}
