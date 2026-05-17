
using Microservice.EntityModels; // To use AddMicroservicedContext method.

public class SensorDataSeeder : DbContextSeeder<MicroserviceContext>
     {
    public override void Seed(MicroserviceContext context)
        {
        // Add your sensor data here
        context.Sensors.AddRange(
            new Sensor { Name = "Temperature" }
            
        );

        context.SaveChanges();
         }
     }