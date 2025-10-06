using Application;
using Domain;
using Microsoft.Extensions.Hosting;

namespace Infrastructure;

public class SensorSimulator : BackgroundService
{
    private readonly ISensorService _service;
    private readonly Random _random = new();
    private readonly string[] _sensors = { "TEMP_01", "TEMP_02", "HUM_01", "HUM_02", "PRESS_01", "PRESS_02" };

    public SensorSimulator(ISensorService service) => _service = service;

    protected override async Task ExecuteAsync(CancellationToken token)
    {
        while (!token.IsCancellationRequested)
        {
            var tasks = Enumerable.Range(0, 10)
                .Select(_ => _service.ProcessAsync(GenerateReading()));
            
            await Task.WhenAll(tasks);
            await Task.Delay(500, token);
        }
    }

    private SensorReading GenerateReading()
    {
        var sensorId = _sensors[_random.Next(_sensors.Length)];
        var type = GetType(sensorId);
        var value = GenerateValue(type);
        return new SensorReading(sensorId, value, type);
    }

    private static SensorType GetType(string id) => id[0] switch
    {
        'T' => SensorType.Temperature,
        'H' => SensorType.Humidity,
        'P' => SensorType.Pressure,
        _ => SensorType.Temperature
    };

    private double GenerateValue(SensorType type) => type switch
    {
        SensorType.Temperature => _random.NextDouble() * 60 - 10 + (_random.NextDouble() < 0.05 ? _random.NextDouble() * 50 : 0),
        SensorType.Humidity => _random.NextDouble() * 80 + 20 + (_random.NextDouble() < 0.05 ? _random.NextDouble() * 30 : 0),
        SensorType.Pressure => _random.NextDouble() * 200 + 950 + (_random.NextDouble() < 0.05 ? _random.NextDouble() * 300 : 0),
        _ => 0
    };
}