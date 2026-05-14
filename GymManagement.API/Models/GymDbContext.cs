using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace GymManagement.API.Models
{
    public class GymDbContext : DbContext
    {
        public DbSet<Plan> Plans { get; set; }
        public DbSet<Member> Members { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.;Database=GymDB;Trusted_Connection=True;TrustServerCertificate=True;");
        }
    }
}