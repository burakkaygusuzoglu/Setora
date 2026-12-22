using System.Collections.ObjectModel;
using System.Text.Json;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Setora.Models;
using Setora.Services;
using Setora.Views;

namespace Setora.ViewModels;

public partial class MembersViewModel : ObservableObject
{
    private const string AllPlans = "All plans";
    private const string AllStatuses = "All";
    private const string StatusActive = "Active";
    private const string StatusExpired = "Expired";
    private const string SortByName = "Name (A-Z)";
    private const string SortByEndDate = "End date (soonest first)";
    private const string SortByJoinDate = "Join date (newest first)";

    private readonly MemberService _memberService;
    private readonly PlanService _planService;
    private readonly ExportService _exportService;

    private List<Member> _allMembers = new();

    public ObservableCollection<Member> Members { get; } = new();
    public ObservableCollection<string> PlanFilterOptions { get; } = new();
    public List<string> StatusOptions { get; } = new() { AllStatuses, StatusActive, StatusExpired };
    public List<string> SortOptions { get; } = new() { SortByName, SortByEndDate, SortByJoinDate };

    [ObservableProperty] private Member? selectedMember;
    [ObservableProperty] private string searchText = string.Empty;
    [ObservableProperty] private string? selectedPlanFilter = AllPlans;
    [ObservableProperty] private string selectedStatus = AllStatuses;
    [ObservableProperty] private string selectedSort = SortByName;
    [ObservableProperty] private string summaryText = string.Empty;

    public MembersViewModel(MemberService memberService, PlanService planService, ExportService exportService)
    {
        _memberService = memberService;
        _planService = planService;
        _exportService = exportService;
    }

    // Events: rebuild the list whenever the search text or a picker changes
    partial void OnSearchTextChanged(string value) => ApplyFilters();
    partial void OnSelectedPlanFilterChanged(string? value) => ApplyFilters();
    partial void OnSelectedStatusChanged(string value) => ApplyFilters();
    partial void OnSelectedSortChanged(string value) => ApplyFilters();

    [RelayCommand]
    private async Task LoadMembersAsync()
    {
        try
        {
            _allMembers = await _memberService.GetAllAsync();

            string previousPlan = SelectedPlanFilter ?? AllPlans;
            var plans = await _planService.GetAllAsync();
            PlanFilterOptions.Clear();
            PlanFilterOptions.Add(AllPlans);
            foreach (var plan in plans)
                PlanFilterOptions.Add(plan.Name);
            SelectedPlanFilter = PlanFilterOptions.Contains(previousPlan) ? previousPlan : AllPlans;

            ApplyFilters();
        }
        catch (Exception ex)
        {
            await ShowAlert("Error", $"Could not load members: {ex.Message}");
        }
    }

    // Search + filter + sort with LINQ
    private void ApplyFilters()
    {
        IEnumerable<Member> query = _allMembers;

        if (!string.IsNullOrWhiteSpace(SearchText))
        {
            string text = SearchText.Trim();
            query = query.Where(m =>
                m.FullName.Contains(text, StringComparison.OrdinalIgnoreCase) ||
                m.Phone.Contains(text) ||
                (m.Email ?? string.Empty).Contains(text, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrEmpty(SelectedPlanFilter) && SelectedPlanFilter != AllPlans)
            query = query.Where(m => m.Plan?.Name == SelectedPlanFilter);

        if (SelectedStatus == StatusActive)
            query = query.Where(m => m.IsActive && !m.IsExpired);
        else if (SelectedStatus == StatusExpired)
            query = query.Where(m => m.IsExpired);

        query = SelectedSort switch
        {
            SortByEndDate => query.OrderBy(m => m.MembershipEndDate),
            SortByJoinDate => query.OrderByDescending(m => m.JoinDate),
            _ => query.OrderBy(m => m.FirstName).ThenBy(m => m.LastName)
        };

        Members.Clear();
        foreach (var member in query)
            Members.Add(member);

        SummaryText = $"Showing {Members.Count} of {_allMembers.Count} members";
    }

    [RelayCommand]
    private async Task AddMemberAsync()
        => await Shell.Current.GoToAsync(nameof(MemberDetailPage));   // no id = new member

    [RelayCommand]
    private async Task EditMemberAsync()
    {
        if (SelectedMember is null)
        {
            await ShowAlert("No selection", "Select a member from the list to edit.");
            return;
        }
        await Shell.Current.GoToAsync($"{nameof(MemberDetailPage)}?id={SelectedMember.Id}");
    }

    [RelayCommand]
    private async Task DeleteMemberAsync()
    {
        if (SelectedMember is null)
        {
            await ShowAlert("No selection", "Select a member from the list to delete.");
            return;
        }

        bool confirm = await Shell.Current.DisplayAlertAsync("Confirm delete",
            $"Delete {SelectedMember.FullName}? Their check-in history will also be deleted.", "Yes", "No");
        if (!confirm) return;

        try
        {
            await _memberService.DeleteAsync(SelectedMember.Id);
            SelectedMember = null;
            await LoadMembersAsync();
        }
        catch (Exception ex)
        {
            await ShowAlert("Error", $"Could not delete the member: {ex.Message}");
        }
    }

    [RelayCommand]
    private async Task ExportCsvAsync()
    {
        if (Members.Count == 0) { await ShowAlert("Nothing to export", "The list is empty."); return; }
        try
        {
            string path = await _exportService.ExportCsvAsync(Members);
            await ShowAlert("Export complete", $"{Members.Count} members saved to:\n{path}");
        }
        catch (Exception ex)
        {
            await ShowAlert("Error", $"Could not export: {ex.Message}");
        }
    }

    [RelayCommand]
    private async Task ExportJsonAsync()
    {
        if (Members.Count == 0) { await ShowAlert("Nothing to export", "The list is empty."); return; }
        try
        {
            string path = await _exportService.ExportJsonAsync(Members);
            await ShowAlert("Export complete", $"{Members.Count} members saved to:\n{path}");
        }
        catch (Exception ex)
        {
            await ShowAlert("Error", $"Could not export: {ex.Message}");
        }
    }

    [RelayCommand]
    private async Task ImportJsonAsync()
    {
        try
        {
            var jsonType = new FilePickerFileType(new Dictionary<DevicePlatform, IEnumerable<string>>
            {
                { DevicePlatform.WinUI, new[] { ".json" } }
            });
            var file = await FilePicker.Default.PickAsync(new PickOptions
            {
                PickerTitle = "Select a Setora JSON file",
                FileTypes = jsonType
            });
            if (file is null) return;   // user cancelled

            var (added, skipped) = await _exportService.ImportJsonAsync(file.FullPath);
            await ShowAlert("Import complete", $"{added} members imported, {skipped} skipped (missing name or unknown plan).");
            await LoadMembersAsync();
        }
        catch (JsonException)
        {
            await ShowAlert("Invalid file", "The selected file is not a valid Setora member export.");
        }
        catch (Exception ex)
        {
            await ShowAlert("Error", $"Could not import: {ex.Message}");
        }
    }

    private static Task ShowAlert(string title, string message)
        => Shell.Current.DisplayAlertAsync(title, message, "OK");
}