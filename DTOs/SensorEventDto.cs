public class SensorEventDto
{
    public string Gate { get; set; } = string.Empty;
    public int NumberOfPeople { get; set; }
    public string Type { get; set; } = string.Empty; // "enter" or "leave"
}
