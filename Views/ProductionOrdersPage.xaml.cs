using MAMiniMES.ViewModels;
using MAMiniMES.Models;

namespace MAMiniMES.Views
{
    public partial class ProductionOrdersPage : ContentPage
    {
        public ProductionOrdersPage()
        {
            InitializeComponent();
        }

        private async void OnOrderSelected(object sender, SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection.FirstOrDefault() is ProductionOrder selectedOrder)
            {
                // Navigate to detail page with order ID
                await Shell.Current.GoToAsync($"{nameof(ProductionOrderDetailPage)}?OrderId={selectedOrder.Id}");
                
                // Clear selection
                ((CollectionView)sender).SelectedItem = null;
            }
        }

        private async void OnOrderTapped(object sender, EventArgs e)
        {
            if (sender is Frame frame && frame.BindingContext is ProductionOrder order)
            {
                await Shell.Current.GoToAsync($"{nameof(ProductionOrderDetailPage)}?OrderId={order.Id}");
            }
        }
    }
}