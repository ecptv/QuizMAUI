using QuizMAUI.Views;

namespace QuizMAUI;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        Routing.RegisterRoute(nameof(QuizPage), typeof(QuizPage));
        Routing.RegisterRoute(nameof(ManageQuestionsPage), typeof(ManageQuestionsPage));
        Routing.RegisterRoute(nameof(AddQuestionPage), typeof(AddQuestionPage));
        Routing.RegisterRoute(nameof(ScoreboardPage), typeof(ScoreboardPage));
        Routing.RegisterRoute(nameof(QuestionDetailPage), typeof(QuestionDetailPage));
    }
}
