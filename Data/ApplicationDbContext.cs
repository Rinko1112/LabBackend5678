using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ServerGame106.Models;

namespace ServerGame106.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<GameLevel> GameLevels => Set<GameLevel>();
        public DbSet<Question> Questions => Set<Question>();
        public DbSet<Region> Regions => Set<Region>();
        public DbSet<LevelResult> LevelResults => Set<LevelResult>();
    }
}
