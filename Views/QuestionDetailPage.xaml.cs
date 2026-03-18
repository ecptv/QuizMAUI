using QuizMAUI.Data;
using QuizMAUI.Models;

namespace QuizMAUI.Views;

[QueryProperty(nameof(QuestionId), "QuestionId")]
public partial class QuestionDetailPage : ContentPage
{
    private readonly DatabaseService _db;
    private Question? _question;

    public int QuestionId { get; set; }

    public QuestionDetailPage(DatabaseService db)
    {
        InitializeComponent();
        _db = db;
    }

    protected override async void OnNavigatedTo(NavigatedToEventArgs args)
    {
        base.OnNavigatedTo(args);
        await LoadQuestionAsync();
    }

    private async Task LoadQuestionAsync()
    {
        _question = await _db.GetQuestionAsync(QuestionId);
        if (_question is null) return;

        // Populare UI
        lblCategoryEmoji.Text = _question.CategoryEmoji;
        lblCategory.Text = _question.Category;
        lblDifficulty.Text = $"{_question.DifficultyEmoji} {_question.DifficultyLabel}";
        lblQuestion.Text = _question.QuestionText;

        lblA.Text = $"A)  {_question.OptionA}";
        lblB.Text = $"B)  {_question.OptionB}";
        lblC.Text = $"C)  {_question.OptionC}";
        lblD.Text = $"D)  {_question.OptionD}";

        // Coloreaza raspunsul corect in verde
        Color correctBg = Color.FromArgb("#E8F5E9");
        Color correctBorder = Color.FromArgb("#4CAF50");

        var frames = new[] { frameA, frameB, frameC, frameD };
        var labels = new[] { lblA, lblB, lblC, lblD };

        for (int i = 0; i < 4; i++)
        {
            if (i == _question.CorrectOption)
            {
                frames[i].BackgroundColor = correctBg;
                frames[i].BorderColor = correctBorder;
                labels[i].TextColor = Color.FromArgb("#2E7D32");
                labels[i].FontAttributes = FontAttributes.Bold;
                labels[i].Text = "✅  " + labels[i].Text;
            }
        }

        btnEdit.Clicked += async (s, e) =>
        {
            await Shell.Current.GoToAsync(nameof(AddQuestionPage), new Dictionary<string, object>
            {
                ["QuestionId"] = _question.Id
            });
        };
    }
}
