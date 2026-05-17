using Microsoft.EntityFrameworkCore; 
using System.IO; // For file path operations

namespace EnvironmentalMonitoring
{
    // Represents your database context
    public class MicroserviceDb : DbContext
    {
        // Properties representing your database tables
        public DbSet<Sensor>? Sensors { get; set; }
        public DbSet<SensorReading>? SensorReadings { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // 'Microservices.db' is in the project's root directory
            string databaseFile = "Microservice.db"; 
            string path = Path.Combine(Environment.CurrentDirectory, databaseFile);
            string connectionString = $"Data Source={path}"; 

            optionsBuilder.UseSqlite(connectionString);

            // Optional: Enable logging for debugging
            #if DEBUG
            optionsBuilder.LogTo(Console.WriteLine) 
                          .EnableSensitiveDataLogging() 
                          .EnableDetailedErrors();
            #endif
        }
    }

    // Models representing the Sensor and SensorReading tables
    public class Sensor 
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }

    public class SensorReading
    {
        public int Id { get; set; }
        public int SensorId { get; set; }
        public DateTime Timestamp { get; set; }
        public decimal value { get; set; }
    }
}
