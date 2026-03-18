using Android.App;
using Android.Content.PM;
using Android.OS;
using Plugin.LocalNotification;

namespace QuizMAUI;

[Activity(
    Theme = "@style/Maui.SplashTheme",
    MainLauncher = true,
    ConfigurationChanges =
        ConfigChanges.ScreenSize |
        ConfigChanges.Orientation |
        ConfigChanges.UiMode |
        ConfigChanges.ScreenLayout |
        ConfigChanges.SmallestScreenSize |
        ConfigChanges.Density)]
public class MainActivity : MauiAppCompatActivity
{
    protected override void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);

        // Creare canal notificari Android
        if (Build.VERSION.SdkInt >= BuildVersionCodes.O)
        {
            var channel = new NotificationChannel(
                "quiz_results",
                "Rezultate Quiz",
                NotificationImportance.High)
            {
                Description = "Notificări după terminarea unui quiz"
            };

            var manager = (NotificationManager?)GetSystemService(NotificationService);
            manager?.CreateNotificationChannel(channel);
        }

        // Solicita permisiune notificari (Android 13+)
        QuizMAUI.Services.NotificationService.RequestPermission();
    }
}
