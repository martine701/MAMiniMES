using MAMiniMES.Models;
using MAMiniMES.Services;
using MAMiniMES.Views;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Input;

namespace MAMiniMES.ViewModels
{
    public class ProductionOrdersViewModel : INotifyPropertyChanged
    {
        private readonly MESDataService _dataService;
        private ObservableCollection<ProductionOrder> _allOrders;
        private ObservableCollection<ProductionOrder> _filteredOrders;
        private string _selectedStatusFilter = "All";
        private string _searchText;

        public ProductionOrdersViewModel()
        {
            _dataService = new MESDataService();
            // Initialize commands
            ViewDetailsCommand = new Command<ProductionOrder>(async (order) => await ViewOrderDetailsAsync(order));
            QuickStartCommand = new Command<ProductionOrder>(async (order) => await QuickStartOrderAsync(order));
            QuickCompleteCommand = new Command<ProductionOrder>(async (order) => await QuickCompleteOrderAsync(order));

            Task.Run(async () => await LoadOrdersAsync());
        }

        public ObservableCollection<ProductionOrder> FilteredOrders
        {
            get => _filteredOrders;
            set { _filteredOrders = value; OnPropertyChanged(); }
        }

        public string SelectedStatusFilter
        {
            get => _selectedStatusFilter;
            set 
            { 
                _selectedStatusFilter = value; 
                OnPropertyChanged();
                ApplyFilter();
            }
        }

        public string SearchText
        {
            get => _searchText;
            set
            {
                _searchText = value;
                OnPropertyChanged();
                ApplyFilter();
            }
        }

        private async Task LoadOrdersAsync()
        {
            var orders = await _dataService.GetProductionOrdersAsync();
            _allOrders = new ObservableCollection<ProductionOrder>(orders);
            ApplyFilter();
        }

        public bool HasOrders => FilteredOrders != null && FilteredOrders.Count > 0;
        public bool HasNoOrders => !HasOrders;


        public ICommand ViewDetailsCommand { get; }
        public ICommand QuickStartCommand { get; }
        public ICommand QuickCompleteCommand { get; }

        
        private void ApplyFilter()
        {
            if (_allOrders == null) return;

            var filtered = _allOrders.AsEnumerable();

            // Filter by status
            if (SelectedStatusFilter != "All")
            {
                var status = Enum.Parse<OrderStatus>(SelectedStatusFilter);
                filtered = filtered.Where(o => o.Status == status);
            }

            // Filter by search text
            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                filtered = filtered.Where(o =>
                    o.OrderNumber.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                    o.ProductName.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                    o.ProductCode.Contains(SearchText, StringComparison.OrdinalIgnoreCase));
            }

            // Sort by Priority (Urgent first), then by Planned Start Date
            filtered = filtered
                .OrderByDescending(o => o.Priority)
                .ThenBy(o => o.PlannedStartDate);

            FilteredOrders = new ObservableCollection<ProductionOrder>(filtered);
        }

        private async Task ViewOrderDetailsAsync(ProductionOrder order)
        {
            if (order != null)
            {
                await Shell.Current.GoToAsync($"{nameof(ProductionOrderDetailPage)}?OrderId={order.Id}");
            }
        }

        private async Task QuickStartOrderAsync(ProductionOrder order)
        {
            if (order != null && order.Status == OrderStatus.Pending)
            {
                order.Status = OrderStatus.InProgress;
                order.ActualStartDate = DateTime.Now;
                await _dataService.UpdateProductionOrderAsync(order);

                // Refresh the list
                await LoadOrdersAsync();

                await Application.Current.MainPage.DisplayAlert(
                    "✅ Order Started",
                    $"Order {order.OrderNumber} has been started!",
                    "OK");
            }
        }

        private async Task QuickCompleteOrderAsync(ProductionOrder order)
        {
            if (order != null && order.Status == OrderStatus.InProgress)
            {
                bool confirm = await Application.Current.MainPage.DisplayAlert(
                    "Complete Order",
                    $"Complete order {order.OrderNumber}?\n\n" +
                    $"Produced: {order.QuantityProduced} / {order.QuantityOrdered}",
                    "Complete",
                    "Cancel");

                if (confirm)
                {
                    order.Status = OrderStatus.Completed;
                    order.ActualEndDate = DateTime.Now;
                    await _dataService.UpdateProductionOrderAsync(order);

                    // Refresh the list
                    await LoadOrdersAsync();

                    await Application.Current.MainPage.DisplayAlert(
                        "✅ Success",
                        $"Order {order.OrderNumber} completed!",
                        "OK");
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
