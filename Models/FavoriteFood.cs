namespace FinalProjectAPI.Models;

public class FavoriteFood
{
    public int Id { get; set; }
    public string FoodName { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty; // Breakfast, Lunch, Snack...
    public int Calories { get; set; }
    public bool IsHealthy { get; set; }
}
