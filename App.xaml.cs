using QuizMAUI.Data;
using QuizMAUI.Views;

namespace QuizMAUI;

public partial class App : Application
{
    public App(DatabaseService db)
    {
        InitializeComponent();

        // Initializare baza de date la pornire
        _ = db.InitializeAsync();

        MainPage = new AppShell();
    }
}
