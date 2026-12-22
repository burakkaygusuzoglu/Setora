using Setora.ViewModels;

namespace Setora.Views;

public partial class CheckInsPage : ContentPage
{
    private readonly CheckInsViewModel _viewModel;

    public CheckInsPage(CheckInsViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadCommand.ExecuteAsync(null);
    }
}
