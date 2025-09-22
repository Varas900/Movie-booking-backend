using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System.IO;

namespace MovieBooking.Infrastructure.Data
{
    public class MovieBookingDbContextFactory : IDesignTimeDbContextFactory<MovieBookingDbContext>
    {
        public MovieBookingDbContext CreateDbContext(string[] args)
        {
            // Build configuration
            var configPath = Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "../MovieBooking.API/appsettings.Development.json"));
            if (!File.Exists(configPath))
            {
                throw new FileNotFoundException($"Could not find appsettings.Development.json at {configPath}");
            }
            var config = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile(configPath, optional: false)
                .AddJsonFile(Path.Combine(Directory.GetCurrentDirectory(), "../MovieBooking.API/appsettings.json"), optional: true)
                .Build();

            var connectionString = config.GetConnectionString("DefaultConnection");
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException("Connection string 'DefaultConnection' is missing or empty.");
            }
            Console.WriteLine($"Using connection string: {connectionString}");

            var optionsBuilder = new DbContextOptionsBuilder<MovieBookingDbContext>();
            optionsBuilder.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));

            return new MovieBookingDbContext(optionsBuilder.Options);
        }
    }
}
