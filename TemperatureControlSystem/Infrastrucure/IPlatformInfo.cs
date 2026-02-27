namespace TemperatureControlSystem.Infrastructure;

public interface IPlatformInfo
{
    bool IsDesktop { get; }
    bool IsMobile { get; }
    bool IsAndroid { get; }
    bool IsIOS { get; }
    bool IsWindows { get; }
    bool IsMacOS { get; }
    bool IsLinux { get; }
}