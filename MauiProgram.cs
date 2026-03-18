using Microsoft.Extensions.Logging;
using QuizMAUI.Data;
using QuizMAUI.ViewModels;
using QuizMAUI.Views;

namespace QuizMAUI;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        // Înregistrare servicii
        builder.Services.AddSingleton<DatabaseService>();

        // ViewModels
        builder.Services.AddTransient<MainViewModel>();
        builder.Services.AddTransient<QuizViewModel>();
        builder.Services.AddTransient<ManageQuestionsViewModel>();
        builder.Services.AddTransient<AddQuestionViewModel>();
        builder.Services.AddTransient<ScoreboardViewModel>();

        // Pages
        builder.Services.AddTransient<MainPage>();
        builder.Services.AddTransient<QuizPage>();
        builder.Services.AddTransient<ManageQuestionsPage>();
        builder.Services.AddTransient<AddQuestionPage>();
        builder.Services.AddTransient<ScoreboardPage>();
        builder.Services.AddTransient<QuestionDetailPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
