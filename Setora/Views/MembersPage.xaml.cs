using Setora.ViewModels;

namespace Setora.Views;

public partial class MembersPage : ContentPage
{
    private readonly MembersViewModel _viewModel;

    public MembersPage(MembersViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;
    }

    // Event: reload every time the page appears (e.g. after saving a member)
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadMembersCommand.ExecuteAsync(null);
    }
}