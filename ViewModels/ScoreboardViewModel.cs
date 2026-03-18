using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using QuizMAUI.Data;
using QuizMAUI.Models;
using System.Collections.ObjectModel;

namespace QuizMAUI.ViewModels;

public partial class ScoreboardViewModel : ObservableObject
{
    private readonly DatabaseService _db;

    [ObservableProperty]
    private ObservableCollection<Score> _scores = new();

    [ObservableProperty]
    private string _bestScoreText = "Nu există scoruri";

    [ObservableProperty]
    private bool _isEmpty;

    public ScoreboardViewModel(DatabaseService db)
    {
        _db = db;
    }

    public async Task LoadAsync()
    {
        var list = await _db.GetAllScoresAsync();
        Scores = new ObservableCollection<Score>(list);
        IsEmpty = Scores.Count == 0;

        if (Scores.Count > 0)
        {
            var best = Scores[0];
            BestScoreText = $"🥇 Record: {best.PlayerName} — {best.CorrectAnswers}/{best.TotalQuestions} ({best.Percentage}%)";
        }
    }

    [RelayCommand]
    private async Task ClearScoresAsync()
    {
        if (Scores.Count == 0) return;

        bool confirm = await Shell.Current.DisplayAlert(
            "🗑️ Șterge Clasamentul",
            "Ești sigur? Toate scorurile vor fi șterse permanent!",
            "Șterge tot", "Anulează");

        if (!confirm) return;

        await _db.DeleteAllScoresAsync();
        Scores.Clear();
        IsEmpty = true;
        BestScoreText = "Nu există scoruri";
    }
}
