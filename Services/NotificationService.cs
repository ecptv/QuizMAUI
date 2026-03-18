namespace QuizMAUI.Services;

/// <summary>
/// Serviciu pentru notificari locale dupa terminarea unui quiz.
/// Foloseste Plugin.LocalNotification.
/// </summary>
public static class NotificationService
{
    public static async Task SendQuizResultAsync(string playerName, int score, int total, string category)
    {
        try
        {
            int percentage = total > 0 ? (score * 100) / total : 0;
            string emoji = percentage >= 80 ? "🏆" : percentage >= 50 ? "👍" : "📚";

            var request = new Plugin.LocalNotification.NotificationRequest
            {
                NotificationId = 1001,
                Title = $"{emoji} Quiz terminat — {category}",
                Description = $"{playerName}: {score}/{total} răspunsuri corecte ({percentage}%)",
                Schedule = new Plugin.LocalNotification.NotificationRequestSchedule
                {
                    NotifyTime = DateTime.Now.AddSeconds(1)
                },
                Android = new Plugin.LocalNotification.AndroidOptions.AndroidOptions
                {
                    ChannelId = "quiz_results",
                    Priority = Plugin.LocalNotification.AndroidOptions.AndroidPriority.High,
                    AutoCancel = true
                }
            };

            await Plugin.LocalNotification.LocalNotificationCenter.Current.Show(request);
        }
        catch
        {
            // Notificarile sunt optionale — ignora erorile silentios
        }
    }

    public static void RequestPermission()
    {
        try
        {
            Plugin.LocalNotification.LocalNotificationCenter.Current.RequestNotificationPermission();
        }
        catch { }
    }
}
