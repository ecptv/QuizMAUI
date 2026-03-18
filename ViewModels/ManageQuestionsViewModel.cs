using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using QuizMAUI.Data;
using QuizMAUI.Models;
using QuizMAUI.Views;
using System.Collections.ObjectModel;

namespace QuizMAUI.ViewModels;

public partial class ManageQuestionsViewModel : ObservableObject
{
    private readonly DatabaseService _db;

    [ObservableProperty]
    private ObservableCollection<Question> _questions = new();

    [ObservableProperty]
    private bool _isEmpty;

    public ManageQuestionsViewModel(DatabaseService db)
    {
        _db = db;
    }

    public async Task LoadAsync()
    {
        var list = await _db.GetAllQuestionsAsync();
        Questions = new ObservableCollection<Question>(list);
        IsEmpty = Questions.Count == 0;
    }

    [RelayCommand]
    private async Task AddQuestionAsync() =>
        await Shell.Current.GoToAsync(nameof(AddQuestionPage));

    [RelayCommand]
    private async Task EditQuestionAsync(Question q)
    {
        await Shell.Current.GoToAsync(nameof(AddQuestionPage), new Dictionary<string, object>
        {
            ["QuestionId"] = q.Id
        });
    }

    [RelayCommand]
    private async Task ShowDetailsAsync(Question q)
    {
        await Shell.Current.GoToAsync(nameof(QuestionDetailPage), new Dictionary<string, object>
        {
            ["QuestionId"] = q.Id
        });
    }

    [RelayCommand]
    private async Task DeleteQuestionAsync(Question q)
    {
        bool confirm = await Shell.Current.DisplayAlert(
            "🗑️ Confirmare Ștergere",
            $"Ștergi întrebarea:\n\n\"{q.QuestionText}\"?",
            "Șterge", "Anulează");

        if (!confirm) return;

        await _db.DeleteQuestionAsync(q.Id);
        Questions.Remove(q);
        IsEmpty = Questions.Count == 0;
    }
}
