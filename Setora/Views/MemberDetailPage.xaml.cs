using Setora.ViewModels;

namespace Setora.Views;

public partial class MemberDetailPage : ContentPage
{
    private readonly MemberDetailViewModel _viewModel;

    public MemberDetailPage(MemberDetailViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.InitializeCommand.ExecuteAsync(null);
    }
}