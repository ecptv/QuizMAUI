using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using QuizMAUI.Data;
using QuizMAUI.Models;
using QuizMAUI.Views;

namespace QuizMAUI.ViewModels;

[QueryProperty(nameof(Category), "Category")]
[QueryProperty(nameof(PlayerName), "PlayerName")]
public partial class QuizViewModel : ObservableObject
{
    private readonly DatabaseService _db;
    private List<Question> _questions = new();
    private IDispatcherTimer? _timer;
    private DateTime _quizStartTime;
    private const int TimerSeconds = 20;
    private const int MaxQuestions = 10;

    [ObservableProperty] private string _category = "Toate";
    [ObservableProperty] private string _playerName = "Elev";
    [ObservableProperty] private Question? _currentQuestion;
    [ObservableProperty] private int _currentIndex;
    [ObservableProperty] private int _correctAnswers;
    [ObservableProperty] private int _timeLeft = TimerSeconds;
    [ObservableProperty] private double _timerProgress = 1.0;
    [ObservableProperty] private string _progressText = "1 / 10";
    [ObservableProperty] private bool _isAnswered;
    [ObservableProperty] private bool _isQuizFinished;
    [ObservableProperty] private bool _isQuizActive = true;
    [ObservableProperty] private string _resultMessage = string.Empty;
    [ObservableProperty] private string _resultEmoji = "🎉";
    [ObservableProperty] private int _finalPercentage;
    [ObservableProperty] private string _totalTimeText = string.Empty;

    // Colori feedback raspunsuri
    [ObservableProperty] private Color _optionAColor = Colors.White;
    [ObservableProperty] private Color _optionBColor = Colors.White;
    [ObservableProperty] private Color _optionCColor = Colors.White;
    [ObservableProperty] private Color _optionDColor = Colors.White;

    public QuizViewModel(DatabaseService db)
    {
        _db = db;
    }

    public async Task LoadQuestionsAsync()
    {
        var all = await _db.GetQuestionsByCategoryAsync(Category);
        _questions = all.OrderBy(_ => Random.Shared.Next())
                        .Take(MaxQuestions)
                        .ToList();

        if (_questions.Count == 0)
        {
            await Shell.Current.DisplayAlert("⚠️", "Nu există întrebări în această categorie!", "OK");
            await Shell.Current.GoToAsync("..");
            return;
        }

        _quizStartTime = DateTime.Now;
        CurrentIndex = 0;
        CorrectAnswers = 0;
        ShowQuestion();
        StartTimer();
    }

    private void ShowQuestion()
    {
        if (CurrentIndex >= _questions.Count)
        {
            FinishQuiz();
            return;
        }

        CurrentQuestion = _questions[CurrentIndex];
        ProgressText = $"{CurrentIndex + 1} / {_questions.Count}";
        IsAnswered = false;
        ResetOptionColors();
        ResetTimer();
    }

    [RelayCommand]
    private void AnswerA() => SelectAnswer(0);

    [RelayCommand]
    private void AnswerB() => SelectAnswer(1);

    [RelayCommand]
    private void AnswerC() => SelectAnswer(2);

    [RelayCommand]
    private void AnswerD() => SelectAnswer(3);

    private void SelectAnswer(int option)
    {
        if (IsAnswered || CurrentQuestion is null) return;
        IsAnswered = true;
        StopTimer();

        bool correct = option == CurrentQuestion.CorrectOption;
        if (correct) CorrectAnswers++;

        HighlightAnswer(option, correct);

        // Asteapta 1.2s apoi trece la urmatoarea
        Task.Delay(1200).ContinueWith(_ =>
        {
            MainThread.BeginInvokeOnMainThread(() =>
            {
                CurrentIndex++;
                ShowQuestion();
            });
        });
    }

    private void HighlightAnswer(int selected, bool correct)
    {
        Color correctColor = Color.FromArgb("#4CAF50");
        Color wrongColor = Color.FromArgb("#F44336");

        // Coloreaza varianta selectata
        SetOptionColor(selected, correct ? correctColor : wrongColor);

        // Daca gresit, arata si raspunsul corect
        if (!correct && CurrentQuestion is not null)
            SetOptionColor(CurrentQuestion.CorrectOption, correctColor);
    }

    private void SetOptionColor(int index, Color color)
    {
        switch (index)
        {
            case 0: OptionAColor = color; break;
            case 1: OptionBColor = color; break;
            case 2: OptionCColor = color; break;
            case 3: OptionDColor = color; break;
        }
    }

    private void ResetOptionColors()
    {
        var white = Colors.White;
        OptionAColor = white;
        OptionBColor = white;
        OptionCColor = white;
        OptionDColor = white;
    }

    // ─── TIMER ───────────────────────────────────────────────────

    private void StartTimer()
    {
        _timer = Application.Current!.Dispatcher.CreateTimer();
        _timer.Interval = TimeSpan.FromSeconds(1);
        _timer.Tick += OnTimerTick;
        _timer.Start();
    }

    private void OnTimerTick(object? sender, EventArgs e)
    {
        TimeLeft--;
        TimerProgress = (double)TimeLeft / TimerSeconds;

        if (TimeLeft <= 0)
        {
            StopTimer();
            if (!IsAnswered)
            {
                // Timp expirat - trece automat
                IsAnswered = true;
                if (CurrentQuestion is not null)
                    SetOptionColor(CurrentQuestion.CorrectOption, Color.FromArgb("#4CAF50"));

                Task.Delay(800).ContinueWith(_ =>
                    MainThread.BeginInvokeOnMainThread(() =>
                    {
                        CurrentIndex++;
                        ShowQuestion();
                    }));
            }
        }
    }

    private void StopTimer()
    {
        _timer?.Stop();
    }

    private void ResetTimer()
    {
        StopTimer();
        TimeLeft = TimerSeconds;
        TimerProgress = 1.0;
        StartTimer();
    }

    // ─── FINISH ──────────────────────────────────────────────────

    private async void FinishQuiz()
    {
        StopTimer();
        int elapsed = (int)(DateTime.Now - _quizStartTime).TotalSeconds;
        FinalPercentage = _questions.Count > 0
            ? (CorrectAnswers * 100) / _questions.Count : 0;

        TotalTimeText = elapsed < 60
            ? $"{elapsed}s"
            : $"{elapsed / 60}m {elapsed % 60}s";

        (ResultEmoji, ResultMessage) = FinalPercentage switch
        {
            >= 90 => ("🏆", "Excelent! Ești un as!"),
            >= 70 => ("🥈", "Foarte bine! Bravo!"),
            >= 50 => ("🥉", "Bine! Mai studiază!"),
            _ => ("📚", "Nu te descuraja! Încearcă din nou!")
        };

        // Salveaza scorul
        await _db.AddScoreAsync(new Score
        {
            PlayerName = PlayerName,
            CorrectAnswers = CorrectAnswers,
            TotalQuestions = _questions.Count,
            Category = Category,
            Date = DateTime.Now.ToString("dd/MM/yyyy HH:mm"),
            TimeSpentSeconds = elapsed
        });

        IsQuizActive = false;
        IsQuizFinished = true;

        // Trimite notificare locala
        await Services.NotificationService.SendQuizResultAsync(
            PlayerName, CorrectAnswers, _questions.Count, Category);
    }

    [RelayCommand]
    private async Task PlayAgainAsync()
    {
        IsQuizFinished = false;
        IsQuizActive = true;
        await LoadQuestionsAsync();
    }

    [RelayCommand]
    private async Task GoHomeAsync()
    {
        StopTimer();
        await Shell.Current.GoToAsync("//MainPage");
    }

    [RelayCommand]
    private async Task ConfirmExitAsync()
    {
        bool exit = await Shell.Current.DisplayAlert(
            "⚠️ Ieșire din Quiz",
            "Ești sigur că vrei să ieși? Progresul va fi pierdut!",
            "Da, ieșire", "Continuă");

        if (exit)
        {
            StopTimer();
            await Shell.Current.GoToAsync("..");
        }
    }
}
