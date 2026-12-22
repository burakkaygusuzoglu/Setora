using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Setora.Models;
using Setora.Services;

namespace Setora.ViewModels;

public partial class CheckInsViewModel : ObservableObject
{
    private readonly MemberService _memberService;
    private readonly CheckInService _checkInService;

    public ObservableCollection<Member> Members { get; } = new();
    public ObservableCollection<CheckIn> CheckIns { get; } = new();

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(MemberInfo))]
    private Member? selectedMember;

    [ObservableProperty] private DateTime? selectedDate = DateTime.Today;
    [ObservableProperty] private string listTitle = "Today's check-ins";

    public string MemberInfo => SelectedMember is null
        ? "Select a member to see their plan and status."
        : $"Plan: {SelectedMember.Plan?.Name}   ·   Ends: {SelectedMember.MembershipEndDate:dd MMM yyyy}   ·   Status: {SelectedMember.StatusText}";

    public CheckInsViewModel(MemberService memberService, CheckInService checkInService)
    {
        _memberService = memberService;
        _checkInService = checkInService;
    }

    // Event: when another date is picked, show that day's check-ins
    partial void OnSelectedDateChanged(DateTime? value) => _ = LoadCheckInsAsync();

    [RelayCommand]
    private async Task LoadAsync()
    {
        try
        {
            int? selectedId = SelectedMember?.Id;
            var members = await _memberService.GetAllAsync();
            Members.Clear();
            foreach (var m in members.OrderBy(m => m.FirstName).ThenBy(m => m.LastName))
                Members.Add(m);
            SelectedMember = Members.FirstOrDefault(m => m.Id == selectedId);

            await LoadCheckInsAsync();
        }
        catch (Exception ex)
        {
            await ShowAlert("Error", $"Could not load data: {ex.Message}");
        }
    }

    private async Task LoadCheckInsAsync()
    {
        try
        {
            DateTime date = (SelectedDate ?? DateTime.Today).Date;
            var list = await _checkInService.GetByDateAsync(date);
            CheckIns.Clear();
            foreach (var c in list)
                CheckIns.Add(c);

            ListTitle = date == DateTime.Today
                ? $"Today's check-ins ({list.Count})"
                : $"Check-ins on {date:dd MMM yyyy} ({list.Count})";
        }
        catch (Exception ex)
        {
            await ShowAlert("Error", $"Could not load check-ins: {ex.Message}");
        }
    }

    [RelayCommand]
    private async Task CheckInAsync()
    {
        if (SelectedMember is null)
        {
            await ShowAlert("No member selected", "Please select a member first.");
            return;
        }
        // Edge cases: expired or inactive members cannot check in
        if (SelectedMember.IsExpired)
        {
            await ShowAlert("Membership expired",
                $"{SelectedMember.FullName}'s membership ended on {SelectedMember.MembershipEndDate:dd MMM yyyy}. Please renew it first.");
            return;
        }
        if (!SelectedMember.IsActive)
        {
            await ShowAlert("Inactive member", $"{SelectedMember.FullName} is marked as inactive.");
            return;
        }

        try
        {
            if (await _checkInService.HasCheckedInTodayAsync(SelectedMember.Id))
            {
                await ShowAlert("Already checked in", $"{SelectedMember.FullName} has already checked in today.");
                return;
            }

            await _checkInService.AddAsync(SelectedMember.Id);
            await ShowAlert("Checked in", $"{SelectedMember.FullName} checked in at {DateTime.Now:HH:mm}.");

            if (SelectedDate?.Date != DateTime.Today)
                SelectedDate = DateTime.Today;      // this reloads the list by itself
            else
                await LoadCheckInsAsync();
        }
        catch (Exception ex)
        {
            await ShowAlert("Error", $"Could not record the check-in: {ex.Message}");
        }
    }

    private static Task ShowAlert(string title, string message)
        => Shell.Current.DisplayAlertAsync(title, message, "OK");
}
