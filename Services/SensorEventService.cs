using Microsoft.EntityFrameworkCore;


public class SensorEventService : ISensorEventService
{
    private readonly AppDbContext _db;

    public SensorEventService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<SensorEventDto>> GetAnalytics(string? gate,
        string? type,
        DateTime? startTime,
        DateTime? endTime, CancellationToken cancellationToken)
    {
        var query = _db.SensorEvents.AsQueryable();

        if (!string.IsNullOrEmpty(gate)) query = query.Where(e => e.Gate == gate);
        if (!string.IsNullOrEmpty(type)) query = query.Where(e => e.Type == type);
        if (startTime.HasValue) query = query.Where(e => e.Timestamp >= startTime.Value);
        if (endTime.HasValue) query = query.Where(e => e.Timestamp <= endTime.Value);

        return await query
            .GroupBy(e => new { e.Gate, e.Type })
            .Select(g => new SensorEventDto
            {
                Gate = g.Key.Gate,
                Type = g.Key.Type,
                NumberOfPeople = g.Sum(e => e.NumberOfPeople)
            })
            .ToListAsync();
    }
}
