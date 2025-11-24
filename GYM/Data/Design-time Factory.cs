using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace GYM.Data
{
    public class GymDbContextFactory : IDesignTimeDbContextFactory<GymDbContext>
    {
        public GymDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<GymDbContext>();


            optionsBuilder.UseSqlServer(
    "Server=.;Database=GymDb;Trusted_Connection=True;Encrypt=True;TrustServerCertificate=True"
);


            return new GymDbContext(optionsBuilder.Options);
        }
    }
}
