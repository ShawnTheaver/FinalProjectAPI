using FinalProjectAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace FinalProjectAPI.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<TeamMember> TeamMembers => Set<TeamMember>();
    public DbSet<Hobby> Hobbies => Set<Hobby>();
    public DbSet<FavoriteFood> FavoriteFoods => Set<FavoriteFood>();
    public DbSet<WorkoutPlan> WorkoutPlans => Set<WorkoutPlan>();
}
