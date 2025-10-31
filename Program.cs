using Microsoft.EntityFrameworkCore;
using System.Threading.Channels;

var builder = WebApplication.CreateBuilder(args);

// EF Core with SQLite
builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseSqlite("Data Source=stadium.db"));

// Event channel
var channel = Channel.CreateUnbounded<SensorEvent>();
builder.Services.AddSingleton(channel);
builder.Services.AddHostedService<SensorEventSimulator>();
builder.Services.AddHostedService<SensorEventConsumer>();

builder.Services.AddScoped<ISensorEventService, SensorEventService>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseMiddleware<ErrorHandlingMiddleware>();
app.UseSwagger();
app.UseSwaggerUI();

app.MapAnalyticsEndpoints();

app.Run();