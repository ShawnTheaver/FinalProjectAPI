using FinalProjectAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace FinalProjectAPI.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext ctx)
    {
        // Only seed when tables are empty
        if (!await ctx.TeamMembers.AnyAsync())
        {
            ctx.TeamMembers.AddRange(
                new TeamMember { FullName = "Sudharshan Theaver", Birthdate = new DateTime(2003, 5, 1), CollegeProgram = "Information Technology", YearInProgram = "Junior" },
                new TeamMember { FullName = "Sample Teammate", Birthdate = new DateTime(2002, 8, 15), CollegeProgram = "Computer Science", YearInProgram = "Senior" }
            );
        }

        if (!await ctx.Hobbies.AnyAsync())
        {
            ctx.Hobbies.AddRange(
                new Hobby { Name = "Guitar", Description = "Practice chords & songs", TimeSpentWeeklyHours = 5, EnjoymentLevel1to10 = 8 },
                new Hobby { Name = "Gaming", Description = "Phaser/JS practice", TimeSpentWeeklyHours = 4, EnjoymentLevel1to10 = 7 },
                new Hobby { Name = "Running", Description = "Morning runs", TimeSpentWeeklyHours = 3, EnjoymentLevel1to10 = 9 }
            );
        }

        if (!await ctx.FavoriteFoods.AnyAsync())
        {
            ctx.FavoriteFoods.AddRange(
                new FavoriteFood { FoodName = "Omelette", Type = "Breakfast", Calories = 300, IsHealthy = true },
                new FavoriteFood { FoodName = "Pancakes", Type = "Breakfast", Calories = 520, IsHealthy = false },
                new FavoriteFood { FoodName = "Yogurt Parfait", Type = "Breakfast", Calories = 250, IsHealthy = true }
            );
        }

        if (!await ctx.WorkoutPlans.AnyAsync())
        {
            ctx.WorkoutPlans.AddRange(
                new WorkoutPlan { Name = "Upper Body Blast", Category = "Strength", DurationMinutes = 45, DifficultyLevel = "Medium" },
                new WorkoutPlan { Name = "HIIT Cardio", Category = "Cardio", DurationMinutes = 30, DifficultyLevel = "Hard" },
                new WorkoutPlan { Name = "Yoga Flow", Category = "Mobility", DurationMinutes = 40, DifficultyLevel = "Easy" }
            );
        }

        await ctx.SaveChangesAsync();
    }
}
