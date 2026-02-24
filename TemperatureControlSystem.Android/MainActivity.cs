using Android.App;
using Android.Content.PM;
using Android.OS;
using Avalonia;
using Avalonia.Android;

namespace TemperatureControlSystem.Android;

[Activity(
    Label = "TemperatureControlSystem.Android",
    Theme = "@style/MyTheme.NoActionBar",
    Icon = "@drawable/icon",
    MainLauncher = true,
    ConfigurationChanges = ConfigChanges.Orientation | ConfigChanges.ScreenSize | ConfigChanges.UiMode)]
public class MainActivity : AvaloniaMainActivity<App>
{
    protected override AppBuilder CustomizeAppBuilder(AppBuilder builder)
    {
        return base.CustomizeAppBuilder(builder)
            .WithInterFont();
    }

    protected override void OnCreate(Bundle savedInstanceState)
    {
        base.OnCreate(savedInstanceState);

        // Разрешаем сетевые операции на главном потоке (для разработки)
        StrictMode.SetThreadPolicy(new StrictMode.ThreadPolicy.Builder()
            .PermitAll()
            .Build());

        // Разрешаем все политики VM
        StrictMode.SetVmPolicy(new StrictMode.VmPolicy.Builder()
            .DetectAll()
            .PenaltyLog()
            .Build());
    }
}
