using Setora.ViewModels;

namespace Setora.Views;

public partial class PlansPage : ContentPage
{
    private readonly PlansViewModel _viewModel;

    // The ViewModel is provided by Dependency Injection
    public PlansPage(PlansViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;   // {Binding ...} expressions in XAML read from this object
    }

    // Event: reload the plans every time the page appears
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadPlansCommand.ExecuteAsync(null);
    }
}
