using Domain;
using Microsoft.AspNetCore.SignalR;

namespace Application;

public record SensorDto(string SensorId, double Value, DateTime Timestamp, string Type, bool IsAnomaly);
public record StatsDto(int Total, double Avg, double Min, double Max, int Anomalies, DateTime LastUpdate);

public interface ISensorService
{
    Task ProcessAsync(SensorReading reading);
    Task<StatsDto> GetStatsAsync();
    Task<IEnumerable<SensorDto>> GetRecentAsync(int count);
}

public class SensorService : ISensorService
{
    private readonly ISensorRepository _repository;
    private readonly IHubContext<SensorHub> _hub;

    public SensorService(ISensorRepository repository, IHubContext<SensorHub> hub)
    {
        _repository = repository;
        _hub = hub;
    }

    public async Task ProcessAsync(SensorReading reading)
    {
        await _repository.AddAsync(reading);
        
        var dto = new SensorDto(reading.SensorId, reading.Value, reading.Timestamp, 
            reading.Type.ToString(), reading.IsAnomaly);
            
        await _hub.Clients.All.SendAsync("SensorData", dto);
        
        if (reading.IsAnomaly)
            await _hub.Clients.All.SendAsync("Alert", 
                $"Anomaly: {reading.Type} sensor {reading.SensorId} = {reading.Value}");
    }

    public async Task<StatsDto> GetStatsAsync()
    {
        var readings = await _repository.GetRecentAsync(1000);
        var list = readings.ToList();
        
        return list.Count == 0 
            ? new StatsDto(0, 0, 0, 0, 0, DateTime.UtcNow)
            : new StatsDto(list.Count, list.Average(r => r.Value), list.Min(r => r.Value),
                list.Max(r => r.Value), list.Count(r => r.IsAnomaly), DateTime.UtcNow);
    }

    public async Task<IEnumerable<SensorDto>> GetRecentAsync(int count)
    {
        var readings = await _repository.GetRecentAsync(count);
        return readings.Select(r => new SensorDto(r.SensorId, r.Value, r.Timestamp, 
            r.Type.ToString(), r.IsAnomaly));
    }
}

public class SensorHub : Hub { }