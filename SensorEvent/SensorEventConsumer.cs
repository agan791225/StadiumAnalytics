using System.Threading.Channels;

public class SensorEventConsumer : BackgroundService
{
    private readonly Channel<SensorEvent> _channel;
    private readonly IServiceProvider _serviceProvider;

    public SensorEventConsumer(Channel<SensorEvent> channel, IServiceProvider serviceProvider)
    {
        _channel = channel;
        _serviceProvider = serviceProvider;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach (var evt in _channel.Reader.ReadAllAsync(stoppingToken))
        {
            using var scope = _serviceProvider.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            db.SensorEvents.Add(evt);
            await db.SaveChangesAsync(stoppingToken);
        }
    }
}