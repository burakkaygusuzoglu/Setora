using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Setora.Models;
using Setora.Services;

namespace Setora.ViewModels;

public partial class DashboardViewModel : ObservableObject
{
    private const double MaxBarHeight = 150;   // pixels
    private const double MaxBarWidth = 320;    // pixels

    private readonly DashboardService _dashboardService;

    [ObservableProperty] private int totalMembers;
    [ObservableProperty] private int activeMembers;
    [ObservableProperty] private int expiredMembers;
    [ObservableProperty] private int todayCheckIns;
    [ObservableProperty] private int expiringSoonCount;

    public ObservableCollection<ChartBar> CheckInBars { get; } = new();
    public ObservableCollection<ChartBar> PlanBars { get; } = new();
    public ObservableCollection<Member> ExpiringSoon { get; } = new();

    public DashboardViewModel(DashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    [RelayCommand]
    private async Task LoadAsync()
    {
        try
        {
            var stats = await _dashboardService.GetStatsAsync();

            TotalMembers = stats.TotalMembers;
            ActiveMembers = stats.ActiveMembers;
            ExpiredMembers = stats.ExpiredMembers;
            TodayCheckIns = stats.TodayCheckIns;
            ExpiringSoonCount = stats.ExpiringSoon.Count;

            // Bar chart: each bar's height is relative to the busiest day
            int maxDay = Math.Max(1, stats.CheckInsLast7Days.Select(d => d.Count).DefaultIfEmpty(0).Max());
            CheckInBars.Clear();
            foreach (var day in stats.CheckInsLast7Days)
            {
                CheckInBars.Add(new ChartBar
                {
                    Label = day.Day == DateTime.Today ? "Today" : day.Day.ToString("ddd"),
                    Value = day.Count,
                    Size = Math.Max(2, MaxBarHeight * day.Count / maxDay)
                });
            }

            // Horizontal bars: members per plan
            int maxPlan = Math.Max(1, stats.MembersByPlan.Select(p => p.Count).DefaultIfEmpty(0).Max());
            PlanBars.Clear();
            foreach (var plan in stats.MembersByPlan)
            {
                PlanBars.Add(new ChartBar
                {
                    Label = plan.PlanName,
                    Value = plan.Count,
                    Size = Math.Max(2, MaxBarWidth * plan.Count / maxPlan)
                });
            }

            ExpiringSoon.Clear();
            foreach (var m in stats.ExpiringSoon)
                ExpiringSoon.Add(m);
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlertAsync("Error", $"Could not load the dashboard: {ex.Message}", "OK");
        }
    }
}
