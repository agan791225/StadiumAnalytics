public static class AnalyticsEndpoint
{
    // Minimal API endpoint
    public static void MapAnalyticsEndpoints(this WebApplication app)
    {
        app.MapGet("/api/analytics", async (
            string? gate,
            string? type,
            DateTime? startTime,
            DateTime? endTime,
            ISensorEventService service,
            CancellationToken cancellationToken) =>
        {
            return Results.Ok(await service.GetAnalytics(gate, type, startTime, endTime, cancellationToken));
        });
    }
}

