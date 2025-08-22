using Microsoft.EntityFrameworkCore;
using NewZealandTrails_Net6.Models.Domain;

namespace NewZealandTrails_Net6.Data;

public class NzWalksDbContext : DbContext
{
    public NzWalksDbContext(DbContextOptions<NzWalksDbContext> options) : base(options)
    {
    }

    public DbSet<Region> Regions { get; set; }
    public DbSet<Walk> Walks{ get; set; }
    public DbSet<WalkDifficulty> WalkDifficulty { get; set; }
}
