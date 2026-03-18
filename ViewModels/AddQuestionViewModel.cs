using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using QuizMAUI.Data;
using QuizMAUI.Models;

namespace QuizMAUI.ViewModels;

[QueryProperty(nameof(QuestionId), "QuestionId")]
public partial class AddQuestionViewModel : ObservableObject
{
    private readonly DatabaseService _db;
    private bool _isEditMode;

    [ObservableProperty] private int _questionId;
    [ObservableProperty] private string _pageTitle = "➕ Adaugă Întrebare";
    [ObservableProperty] private string _questionText = string.Empty;
    [ObservableProperty] private string _optionA = string.Empty;
    [ObservableProperty] private string _optionB = string.Empty;
    [ObservableProperty] private string _optionC = string.Empty;
    [ObservableProperty] private string _optionD = string.Empty;
    [ObservableProperty] private string _selectedCorrect = "A";
    [ObservableProperty] private string _selectedCategory = "Matematică";
    [ObservableProperty] private string _selectedDifficulty = "Ușor";

    public List<string> Categories { get; } = new()
    {
        "Matematică", "Fizică", "Chimie", "Biologie", "Istorie", "Geografie"
    };

    public List<string> Difficulties { get; } = new() { "Ușor", "Mediu", "Dificil" };
    public List<string> CorrectOptions { get; } = new() { "A", "B", "C", "D" };

    public AddQuestionViewModel(DatabaseService db)
    {
        _db = db;
    }

    public async Task LoadAsync()
    {
        if (QuestionId <= 0) return;

        var q = await _db.GetQuestionAsync(QuestionId);
        if (q is null) return;

        _isEditMode = true;
        PageTitle = "✏️ Editează Întrebarea";
        QuestionText = q.QuestionText;
        OptionA = q.OptionA;
        OptionB = q.OptionB;
        OptionC = q.OptionC;
        OptionD = q.OptionD;
        SelectedCorrect = q.CorrectOption switch
        {
            0 => "A", 1 => "B", 2 => "C", 3 => "D", _ => "A"
        };
        SelectedCategory = q.Category;
        SelectedDifficulty = q.DifficultyLabel;
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        // ─── Validare ───────────────────────────────────────────
        if (string.IsNullOrWhiteSpace(QuestionText) || QuestionText.Length < 5)
        {
            await Shell.Current.DisplayAlert("⚠️ Eroare",
                "Textul întrebării trebuie să aibă cel puțin 5 caractere!", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(OptionA) || string.IsNullOrWhiteSpace(OptionB) ||
            string.IsNullOrWhiteSpace(OptionC) || string.IsNullOrWhiteSpace(OptionD))
        {
            await Shell.Current.DisplayAlert("⚠️ Eroare",
                "Toate cele 4 variante de răspuns sunt obligatorii!", "OK");
            return;
        }

        int correctIndex = SelectedCorrect switch
        {
            "A" => 0, "B" => 1, "C" => 2, "D" => 3, _ => 0
        };

        int difficulty = SelectedDifficulty switch
        {
            "Ușor" => 1, "Mediu" => 2, "Dificil" => 3, _ => 1
        };

        var question = new Question
        {
            Id = _isEditMode ? QuestionId : 0,
            QuestionText = QuestionText.Trim(),
            OptionA = OptionA.Trim(),
            OptionB = OptionB.Trim(),
            OptionC = OptionC.Trim(),
            OptionD = OptionD.Trim(),
            CorrectOption = correctIndex,
            Category = SelectedCategory,
            Difficulty = difficulty
        };

        if (_isEditMode)
            await _db.UpdateQuestionAsync(question);
        else
            await _db.AddQuestionAsync(question);

        await Shell.Current.DisplayAlert("✅ Succes",
            _isEditMode ? "Întrebare actualizată!" : "Întrebare adăugată!", "OK");

        await Shell.Current.GoToAsync("..");
    }

    [RelayCommand]
    private async Task ClearAsync()
    {
        bool confirm = await Shell.Current.DisplayAlert(
            "Golire formular", "Ștergi toate datele introduse?", "Da", "Nu");
        if (!confirm) return;

        QuestionText = string.Empty;
        OptionA = string.Empty;
        OptionB = string.Empty;
        OptionC = string.Empty;
        OptionD = string.Empty;
        SelectedCorrect = "A";
        SelectedCategory = "Matematică";
        SelectedDifficulty = "Ușor";
    }

    [RelayCommand]
    private async Task GoBackAsync()
    {
        bool hasData = !string.IsNullOrWhiteSpace(QuestionText) ||
                       !string.IsNullOrWhiteSpace(OptionA);

        if (hasData)
        {
            bool leave = await Shell.Current.DisplayAlert(
                "Ieșire", "Ieși fără să salvezi?", "Da", "Nu");
            if (!leave) return;
        }

        await Shell.Current.GoToAsync("..");
    }
}
