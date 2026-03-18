using QuizMAUI.ViewModels;

namespace QuizMAUI.Views;

public partial class AddQuestionPage : ContentPage
{
    private readonly AddQuestionViewModel _vm;

    public AddQuestionPage(AddQuestionViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
        BindingContext = vm;
    }

    protected override async void OnNavigatedTo(NavigatedToEventArgs args)
    {
        base.OnNavigatedTo(args);
        await _vm.LoadAsync();
    }
}
