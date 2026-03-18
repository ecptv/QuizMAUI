using QuizMAUI.ViewModels;

namespace QuizMAUI.Views;

public partial class ScoreboardPage : ContentPage
{
    private readonly ScoreboardViewModel _vm;

    public ScoreboardPage(ScoreboardViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
        BindingContext = vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.LoadAsync();
    }
}
