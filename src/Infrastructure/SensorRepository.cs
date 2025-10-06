using Domain;
using System.Collections.Concurrent;

namespace Infrastructure;

public class SensorRepository : ISensorRepository
{
    private readonly ConcurrentQueue<SensorReading> _readings = new();
    private readonly object _lock = new();
    private const int MaxCapacity = 100000;

    public Task AddAsync(SensorReading reading)
    {
        lock (_lock)
        {
            _readings.Enqueue(reading);
            while (_readings.Count > MaxCapacity)
                _readings.TryDequeue(out _);
        }
        return Task.CompletedTask;
    }

    public Task<IEnumerable<SensorReading>> GetRecentAsync(int count)
    {
        var result = _readings.ToArray()
            .OrderByDescending(r => r.Timestamp)
            .Take(count);
        return Task.FromResult<IEnumerable<SensorReading>>(result);
    }

    public Task PurgeOldAsync(DateTime cutoff)
    {
        lock (_lock)
        {
            var valid = _readings.ToArray().Where(r => r.Timestamp > cutoff).ToArray();
            _readings.Clear();
            foreach (var reading in valid)
                _readings.Enqueue(reading);
        }
        return Task.CompletedTask;
    }

    public Task<int> CountAsync() => Task.FromResult(_readings.Count);
}