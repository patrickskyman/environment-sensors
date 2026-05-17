using EnvironmentalMonitoring;
//using Microservice.EntityModels.AutoGen;
using Microsoft.EntityFrameworkCore; 
// To use RelationalEventId.
using Microsoft.EntityFrameworkCore.Diagnostics;

//namespace Microservice.EntityModels; // Ensure you have the correct namespace

public class MicroserviceDb : DbContext
    {
        // Properties representing your Sensor and SensorReading tables
        public DbSet<Sensor>? Sensors { get; set; }
        public DbSet<SensorReading>? SensorReadings { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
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

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // No default values or additional model configurations are needed as of now 
            // If you need to define relationships or additional constraints, add them here.
        }
    }
