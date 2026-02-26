namespace TemperatureControlSystem.Models;

public class UserDisplayModel
{
    public int UserId { get; set; }
    public string UserLogin { get; set; } = string.Empty;
    public string UserFullName { get; set; } = string.Empty;
    public string UserPosition { get; set; } = string.Empty;
    public string RoleName { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public string IsActiveText => IsActive ? "Активен" : "Заблокирован";
    public string IsActiveColor => IsActive ? "#2E7D32" : "#C62828";
    public User UserObject { get; set; } = null!;
}