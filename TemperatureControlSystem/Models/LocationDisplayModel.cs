namespace TemperatureControlSystem.Models;

public class LocationDisplayModel
{
    public int LocationId { get; set; }
    public string LocationName { get; set; } = string.Empty;
    public int RefrigeratorsCount { get; set; }
    public int MeasurementsCount { get; set; }
    public Location LocationObject { get; set; } = null!;
}