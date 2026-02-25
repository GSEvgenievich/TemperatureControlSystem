namespace TemperatureControlSystem.Models;

public class RefrigeratorFullDisplayModel
{
    public int RefrigeratorId { get; set; }
    public string RefrigeratorName { get; set; } = string.Empty;
    public int LocationId { get; set; }
    public string LocationName { get; set; } = string.Empty;
    public decimal MinTemp { get; set; }
    public decimal MaxTemp { get; set; }
    public int ReminderHours { get; set; }
    public string ReminderText => $"Каждые {ReminderHours} ч";
    public bool IsActive { get; set; }
    public string IsActiveText => IsActive ? "Активен" : "Неактивен";
    public string IsActiveColor => IsActive ? "#2E7D32" : "#C62828";
    public int TotalMeasurements { get; set; }
    public Refrigerator RefrigeratorObject { get; set; } = null!;
}