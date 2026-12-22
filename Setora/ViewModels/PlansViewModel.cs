using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Setora.Models;
using Setora.Services;

namespace Setora.ViewModels;

public partial class PlansViewModel : ObservableObject
{
    private readonly PlanService _planService;

    // Plans shown in the list. ObservableCollection updates the UI automatically
    public ObservableCollection<MembershipPlan> Plans { get; } = new();

    // [ObservableProperty]: when the value changes, the UI is notified (data binding)
    [ObservableProperty] private MembershipPlan? selectedPlan;
    [ObservableProperty] private string name = string.Empty;
    [ObservableProperty] private string duration = string.Empty;
    [ObservableProperty] private string price = string.Empty;
    [ObservableProperty] private string description = string.Empty;
    [ObservableProperty] private string formTitle = "New Plan";

    public PlansViewModel(PlanService planService)
    {
        _planService = planService;
    }

    // Event: when a plan is selected in the list, fill the form
    partial void OnSelectedPlanChanged(MembershipPlan? value)
    {
        if (value is null) return;
        Name = value.Name;
        Duration = value.DurationInMonths.ToString();
        Price = value.Price.ToString();
        Description = value.Description ?? string.Empty;
        FormTitle = "Edit Plan";
    }

    // [RelayCommand]: generates a command named "LoadPlansCommand"
    [RelayCommand]
    private async Task LoadPlansAsync()
    {
        try
        {
            var list = await _planService.GetAllAsync();
            Plans.Clear();
            foreach (var plan in list)
                Plans.Add(plan);
        }
        catch (Exception ex)
        {
            await ShowAlert("Error", $"Could not load plans: {ex.Message}");
        }
    }

    [RelayCommand]
    private void NewPlan()
    {
        SelectedPlan = null;
        Name = string.Empty;
        Duration = string.Empty;
        Price = string.Empty;
        Description = string.Empty;
        FormTitle = "New Plan";
    }

    [RelayCommand]
    private async Task SavePlanAsync()
    {
        // --- Validation: friendly messages for invalid input ---
        if (string.IsNullOrWhiteSpace(Name))
        {
            await ShowAlert("Missing information", "Plan name cannot be empty.");
            return;
        }
        if (!int.TryParse(Duration, out int months) || months < 1 || months > 36)
        {
            await ShowAlert("Invalid duration", "Duration must be a whole number between 1 and 36 months.");
            return;
        }
        if (!decimal.TryParse(Price, out decimal priceValue) || priceValue <= 0)
        {
            await ShowAlert("Invalid price", "Price must be a number greater than 0.");
            return;
        }

        try
        {
            var plan = new MembershipPlan
            {
                Id = SelectedPlan?.Id ?? 0,   // existing plan -> update, otherwise -> new
                Name = Name.Trim(),
                DurationInMonths = months,
                Price = priceValue,
                Description = Description.Trim()
            };

            if (plan.Id == 0)
                await _planService.AddAsync(plan);
            else
                await _planService.UpdateAsync(plan);

            await ShowAlert("Saved", "The plan was saved successfully.");
            NewPlan();
            await LoadPlansAsync();
        }
        catch (Exception ex)
        {
            await ShowAlert("Error", $"Could not save the plan: {ex.Message}");
        }
    }

    [RelayCommand]
    private async Task DeletePlanAsync()
    {
        if (SelectedPlan is null)
        {
            await ShowAlert("No selection", "Select a plan from the list to delete it.");
            return;
        }

        bool confirm = await Shell.Current.DisplayAlertAsync(
            "Confirm delete", $"Delete the plan '{SelectedPlan.Name}'?", "Yes", "No");
        if (!confirm) return;

        try
        {
            bool deleted = await _planService.DeleteAsync(SelectedPlan.Id);
            if (!deleted)
            {
                await ShowAlert("Cannot delete", "This plan still has members. Move them to another plan first.");
                return;
            }
            NewPlan();
            await LoadPlansAsync();
        }
        catch (Exception ex)
        {
            await ShowAlert("Error", $"Could not delete the plan: {ex.Message}");
        }
    }

    private static Task ShowAlert(string title, string message)
        => Shell.Current.DisplayAlertAsync(title, message, "OK");
}
