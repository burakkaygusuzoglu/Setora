using System.Globalization;
using Microsoft.Extensions.Logging;
using Setora.Data;
using Setora.Services;
using Setora.ViewModels;
using Setora.Views;

namespace Setora
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            // English formats for the whole app (numbers: 1,500 - dates: 16 Dec 2026)
            var culture = new CultureInfo("en-US");
            CultureInfo.DefaultThreadCurrentCulture = culture;
            CultureInfo.DefaultThreadCurrentUICulture = culture;
            CultureInfo.CurrentCulture = culture;
            CultureInfo.CurrentUICulture = culture;

            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if DEBUG
            builder.Logging.AddDebug();
#endif

            // Dependency Injection
            builder.Services.AddSingleton<PlanService>();
            builder.Services.AddSingleton<MemberService>();
            builder.Services.AddSingleton<ExportService>();
            builder.Services.AddSingleton<CheckInService>();
            builder.Services.AddSingleton<DashboardService>();

            builder.Services.AddTransient<DashboardViewModel>();
            builder.Services.AddTransient<DashboardPage>();
            builder.Services.AddTransient<PlansViewModel>();
            builder.Services.AddTransient<PlansPage>();
            builder.Services.AddTransient<MembersViewModel>();
            builder.Services.AddTransient<MembersPage>();
            builder.Services.AddTransient<MemberDetailViewModel>();
            builder.Services.AddTransient<MemberDetailPage>();
            builder.Services.AddTransient<CheckInsViewModel>();
            builder.Services.AddTransient<CheckInsPage>();
            builder.Services.AddTransient<AboutPage>();

            // Create the database (if it does not exist) and add demo data when the app starts
            try
            {
                using var db = new AppDbContext();
                db.Database.EnsureCreated();
                DemoDataSeeder.Seed(db);
                DemoDataSeeder.SeedCheckIns(db);
                System.Diagnostics.Debug.WriteLine(
                    $"[Setora] Database: {AppDbContext.DbPath} | Plans: {db.Plans.Count()} | Members: {db.Members.Count()}");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[Setora] Database error: {ex.Message}");
            }

            return builder.Build();
        }
    }
}
