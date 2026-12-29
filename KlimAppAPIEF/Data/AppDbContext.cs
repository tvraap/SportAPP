using KlimAppAPIEF.Models;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace KlimAppAPIEF.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Wall> Walls => Set<Wall>();
    public DbSet<ClimbingRoute> Routes => Set<ClimbingRoute>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Wall>().HasData(new Wall { Id = 1, Name = "Boulderhoek", Height = 4.5 });
        b.Entity<ClimbingRoute>().HasData(new ClimbingRoute
        { Id = 1, Name = "Eerste grip", Grade = "5a", Color = "Blauw", WallId = 1 });
    }
}
