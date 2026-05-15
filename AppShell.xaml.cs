
using MAMiniMES.Views;

namespace MAMiniMES
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            
            // Register navigation routes for pages not in TabBar
            Routing.RegisterRoute(nameof(DashboardPage), typeof(DashboardPage));
            Routing.RegisterRoute(nameof(ProductionOrdersPage), typeof(ProductionOrdersPage));
            Routing.RegisterRoute(nameof(ProductionOrderDetailPage), typeof(ProductionOrderDetailPage));
        }
    }
}