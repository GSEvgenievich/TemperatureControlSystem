using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using System;

namespace TemperatureControlSystem.Infrastructure;

public class PlatformInfo : IPlatformInfo
{
    public bool IsDesktop =>
        Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime;

    public bool IsMobile =>
        Application.Current?.ApplicationLifetime is ISingleViewApplicationLifetime;

    public bool IsAndroid => IsMobile && OperatingSystem.IsAndroid();
    public bool IsIOS => IsMobile && OperatingSystem.IsIOS();
    public bool IsWindows => IsDesktop && OperatingSystem.IsWindows();
    public bool IsMacOS => IsDesktop && OperatingSystem.IsMacOS();
    public bool IsLinux => IsDesktop && OperatingSystem.IsLinux();
}