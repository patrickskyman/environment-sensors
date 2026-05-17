using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Microservice.EntityModels;

public partial class MicroserviceContext : DbContext // Renamed the class
{
    public MicroserviceContext()
        {
        }

    public MicroserviceContext(DbContextOptions<MicroserviceContext> options)
            : base(options)
        {
        }

    public virtual DbSet<Sensor> Sensors { get; set; } 
    public virtual DbSet<SensorReading> SensorReadings { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
            {
                string database = "Microservice.db"; // Your database name
                string dir = Environment.CurrentDirectory; 
                string path = Path.Combine(dir, database); // Assume db in the root directory

                // Remove the microservice specific logging, or modify for your project's logging needs

                optionsBuilder.UseSqlite($"Data Source={path}");

                // Keep this logging if you want to see SQL statements for debugging
                #if DEBUG
                 optionsBuilder.LogTo(Console.WriteLine) 
                               .EnableSensitiveDataLogging() 
                               .EnableDetailedErrors();
                #endif
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // No default values needed for our Sensor/SensorReading models

            // (Remove any leftover Microservice-specific model building)
        }
    }

    // Your Sensor and SensorReading models
    public class Sensor 
    {
        public int id { get; set; }
        public string name { get; set; }
    }

    public class SensorReading
    {
        public int id { get; set; }
        public int sensorId { get; set; }
        public DateTime timestamp { get; set; }
        public decimal value { get; set; }
    }

