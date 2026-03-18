using QuizMAUI.ViewModels;

namespace QuizMAUI.Views;

public partial class ManageQuestionsPage : ContentPage
{
    private readonly ManageQuestionsViewModel _vm;

    public ManageQuestionsPage(ManageQuestionsViewModel vm)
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
