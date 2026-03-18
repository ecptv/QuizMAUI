using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using QuizMAUI.Data;
using QuizMAUI.Views;

namespace QuizMAUI.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly DatabaseService _db;

    [ObservableProperty]
    private List<string> _categories = new();

    [ObservableProperty]
    private string _selectedCategory = "Toate";

    [ObservableProperty]
    private string _playerName = string.Empty;

    [ObservableProperty]
    private int _questionsCount;

    [ObservableProperty]
    private string _welcomeMessage = "Bun venit!";

    public MainViewModel(DatabaseService db)
    {
        _db = db;
        LoadPlayerName();
    }

    private void LoadPlayerName()
    {
        PlayerName = Preferences.Get("player_name", "Elev");
        WelcomeMessage = $"Bun venit, {PlayerName}! 👋";
    }

    public async Task LoadAsync()
    {
        Categories = await _db.GetCategoriesAsync();
        QuestionsCount = await _db.GetQuestionsCountAsync();
        LoadPlayerName();
    }

    [RelayCommand]
    private async Task StartQuizAsync()
    {
        if (string.IsNullOrWhiteSpace(PlayerName))
        {
            await Shell.Current.DisplayAlert("⚠️ Atenție",
                "Introdu mai întâi numele tău în Setări!", "OK");
            return;
        }

        Preferences.Set("last_category", SelectedCategory);

        await Shell.Current.GoToAsync(nameof(QuizPage), new Dictionary<string, object>
        {
            ["Category"] = SelectedCategory,
            ["PlayerName"] = PlayerName
        });
    }

    [RelayCommand]
    private async Task GoToManageAsync() =>
        await Shell.Current.GoToAsync(nameof(ManageQuestionsPage));

    [RelayCommand]
    private async Task GoToScoreboardAsync() =>
        await Shell.Current.GoToAsync(nameof(ScoreboardPage));

    [RelayCommand]
    private async Task ShowSettingsAsync()
    {
        string? name = await Shell.Current.DisplayPromptAsync(
            "⚙️ Setări",
            "Introdu numele tău:",
            "Salvează", "Anulează",
            PlayerName, 30);

        if (name is null) return;

        if (string.IsNullOrWhiteSpace(name))
        {
            await Shell.Current.DisplayAlert("⚠️", "Numele nu poate fi gol!", "OK");
            return;
        }

        PlayerName = name.Trim();
        Preferences.Set("player_name", PlayerName);
        WelcomeMessage = $"Bun venit, {PlayerName}! 👋";
    }
}
