using GymManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace GymManagementSystem.Contexts
{
    public class GymDbContext:DbContext
    {

        public GymDbContext(DbContextOptions options):base(options)
        {
             
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }

        public DbSet<Member> Members { get; set; }
        public DbSet<Trainer> trainers { get; set; }
        public DbSet<Session> Sessions { get; set; }
        public DbSet<Plan> plans { get; set; }
        public DbSet<MemberShip> MemberShips { get; set; }






    }
}
