public interface ISensorEventService
{
    public Task<List<SensorEventDto>> GetAnalytics(string? gate,
        string? type,
        DateTime? startTime,
        DateTime? endTime, CancellationToken cancellationToken);
}
