using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Setora.Models;
using Setora.Services;
using System.Collections.ObjectModel;
using System.Net.Mail;
using Windows.Networking;
using static Microsoft.Maui.ApplicationModel.Permissions;

namespace Setora.ViewModels;

// IQueryAttributable: receives the "id" sent with the navigation (edit mode)
public partial class MemberDetailViewModel : ObservableObject, IQueryAttributable
{
    private readonly MemberService _memberService;
    private readonly PlanService _planService;

    private int _memberId;          // 0 = new member
    private bool _isInitialized;

    public ObservableCollection<MembershipPlan> Plans { get; } = new();

    [ObservableProperty] private string pageTitle = "New Member";
    [ObservableProperty] private string firstName = string.Empty;
    [ObservableProperty] private string lastName = string.Empty;
    [ObservableProperty] private string phone = string.Empty;
    [ObservableProperty] private string email = string.Empty;
    [ObservableProperty] private DateTime? birthDate = new DateTime(2000, 1, 1);
    [ObservableProperty] private bool isActive = true;

    // When the start date or the plan changes, the end date text is refreshed too
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(EndDateText))]
    private DateTime? joinDate = DateTime.Today;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(EndDateText))]
    private MembershipPlan? selectedPlan;

    // End date = start date + plan duration (calculated)
    private DateTime EndDate => (JoinDate ?? DateTime.Today).Date.AddMonths(SelectedPlan?.DurationInMonths ?? 0);
    public string EndDateText => SelectedPlan is null ? "Select a plan" : EndDate.ToString("dd MMM yyyy");

    public MemberDetailViewModel(MemberService memberService, PlanService planService)
    {
        _memberService = memberService;
        _planService = planService;
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("id", out var value) && int.TryParse(value?.ToString(), out int id))
            _memberId = id;
    }

    [RelayCommand]
    private async Task InitializeAsync()
    {
        if (_isInitialized) return;
        _isInitialized = true;

        try
        {
            var plans = await _planService.GetAllAsync();
            Plans.Clear();
            foreach (var plan in plans)
                Plans.Add(plan);

            if (_memberId == 0) return;

            var member = await _memberService.GetByIdAsync(_memberId);
            if (member is null)
            {
                await ShowAlert("Not found", "This member no longer exists.");
                await Shell.Current.GoToAsync("..");
                return;
            }

            PageTitle = "Edit Member";
            FirstName = member.FirstName;
            LastName = member.LastName;
            Phone = member.Phone;
            Email = member.Email ?? string.Empty;
            BirthDate = member.BirthDate;
            JoinDate = member.JoinDate;
            IsActive = member.IsActive;
            SelectedPlan = Plans.FirstOrDefault(p => p.Id == member.PlanId);
        }
        catch (Exception ex)
        {
            await ShowAlert("Error", $"Could not load the form: {ex.Message}");
        }
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        // --- Validation ---
        if (string.IsNullOrWhiteSpace(FirstName) || string.IsNullOrWhiteSpace(LastName))
        {
            await ShowAlert("Missing information", "First name and last name are required.");
            return;
        }
        int digitCount = Phone.Count(char.IsDigit);
        if (digitCount < 9 || digitCount > 15)
        {
            await ShowAlert("Invalid phone", "Phone number must contain 9 to 15 digits.");
            return;
        }
        if (!string.IsNullOrWhiteSpace(Email) && !MailAddress.TryCreate(Email.Trim(), out _))
        {
            await ShowAlert("Invalid email", "Please enter a valid email address, e.g. name@example.com.");
            return;
        }
        if (BirthDate is null || BirthDate.Value.Date >= DateTime.Today)
        {
            await ShowAlert("Invalid birth date", "Birth date must be in the past.");
            return;
        }
        if (SelectedPlan is null)
        {
            await ShowAlert("Missing information", "Please select a membership plan.");
            return;
        }

        try
        {
            var member = new Member
            {
                Id = _memberId,
                FirstName = FirstName.Trim(),
                LastName = LastName.Trim(),
                Phone = Phone.Trim(),
                Email = string.IsNullOrWhiteSpace(Email) ? null : Email.Trim(),
                BirthDate = BirthDate.Value.Date,
                JoinDate = (JoinDate ?? DateTime.Today).Date,
                MembershipEndDate = EndDate,
                IsActive = IsActive,
                PlanId = SelectedPlan.Id
            };

            if (_memberId == 0)
                await _memberService.AddAsync(member);
            else
                await _memberService.UpdateAsync(member);

            await ShowAlert("Saved", $"{member.FullName} was saved successfully.");
            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            await ShowAlert("Error", $"Could not save the member: {ex.Message}");
        }
    }

    [RelayCommand]
    private async Task CancelAsync() => await Shell.Current.GoToAsync("..");

    private static Task ShowAlert(string title, string message)
        => Shell.Current.DisplayAlertAsync(title, message, "OK");
}