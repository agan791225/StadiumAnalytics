using System.Threading.Channels;

public class SensorEventSimulator : BackgroundService
{
    private readonly Channel<SensorEvent> _channel;

    public SensorEventSimulator(Channel<SensorEvent> channel) => _channel = channel;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var gates = new[] { "Gate A", "Gate B", "Gate C", "Gate D" };
        var types = new[] { "enter", "leave" };

        while (!stoppingToken.IsCancellationRequested)
        {
            var evt = new SensorEvent
            {
                Gate = gates[Random.Shared.Next(gates.Length)],
                Type = types[Random.Shared.Next(types.Length)],
                Timestamp = DateTime.UtcNow,
                NumberOfPeople = Random.Shared.Next(1, 20)
            };

            await _channel.Writer.WriteAsync(evt, stoppingToken);
            await Task.Delay(10000, stoppingToken);
        }
    }
}