namespace Domain;

public class SensorReading
{
    public Guid Id { get; }
    public string SensorId { get; }
    public double Value { get; }
    public DateTime Timestamp { get; }
    public SensorType Type { get; }
    public bool IsAnomaly { get; }

    public SensorReading(string sensorId, double value, SensorType type)
    {
        Id = Guid.NewGuid();
        SensorId = sensorId;
        Value = value;
        Type = type;
        Timestamp = DateTime.UtcNow;
        IsAnomaly = DetectAnomaly(value, type);
    }

    private static bool DetectAnomaly(double value, SensorType type) => type switch
    {
        SensorType.Temperature => value < -40 || value > 85,
        SensorType.Humidity => value < 0 || value > 100,
        SensorType.Pressure => value < 800 || value > 1200,
        _ => false
    };
}

public enum SensorType { Temperature, Humidity, Pressure }

public interface ISensorRepository
{
    Task AddAsync(SensorReading reading);
    Task<IEnumerable<SensorReading>> GetRecentAsync(int count);
    Task PurgeOldAsync(DateTime cutoff);
    Task<int> CountAsync();
}