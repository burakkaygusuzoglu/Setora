using Setora.Data;

namespace Setora.Views;

public partial class AboutPage : ContentPage
{
    public AboutPage()
    {
        InitializeComponent();
        VersionLabel.Text = $"Version {AppInfo.Current.VersionString}";
        DbPathLabel.Text = $"Database file: {AppDbContext.DbPath}";
    }
}