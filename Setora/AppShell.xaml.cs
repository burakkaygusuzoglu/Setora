using Setora.Views;

namespace Setora
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            // Pages opened by navigation (not from the menu) need a registered route
            Routing.RegisterRoute(nameof(MemberDetailPage), typeof(MemberDetailPage));
        }
    }
}