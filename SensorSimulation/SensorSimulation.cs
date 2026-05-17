// SensorSimulation Project
using Microservice.EntityModels; 

// A basic interface to enforce common behavior among different sensor types
public interface ISensor
{
    double GenerateReading(); // Generates a simulated reading
}

// Temperature Sensor
public class TemperatureSensor : ISensor
{
    private readonly Random _random = new Random(); // For generating random values
    private readonly MicroserviceContext _dbContext;

    public TemperatureSensor(MicroserviceContext dbContext) 
    {
        _dbContext = dbContext;
    }
    public double GenerateReading()
    {
        double temp = _random.NextDouble() * (39 - (-20)) + (-20);   

        var reading = new SensorReading()
        {
            sensorId = 1, // Replace with code to dynamically retrieve the ID 
            timestamp = DateTime.Now,
            value = (decimal)temp 
        };

        _dbContext.SensorReadings.Add(reading);
        _dbContext.SaveChanges();

        return temp;  
    }

}
