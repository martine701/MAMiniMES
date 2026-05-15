using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Input;
using MAMiniMES.Models;
using MAMiniMES.Services;
using Microcharts;
using SkiaSharp;
using Entry = Microcharts.ChartEntry;

namespace MAMiniMES.ViewModels
{
    public class ProductionOrderDetailViewModel : INotifyPropertyChanged
    {
        private readonly MESDataService _dataService;
        private ProductionOrder _order;
        private bool _isLoading;
        private Chart _qualityChart;

        public ProductionOrderDetailViewModel()
        {
            _dataService = new MESDataService();
            
            // Commands
            ReportProductionCommand = new Command(async () => await ReportProductionAsync());
            AddQualityCheckCommand = new Command(async () => await AddQualityCheckAsync());
            StartOrderCommand = new Command(async () => await StartOrderAsync());
            CompleteOrderCommand = new Command(async () => await CompleteOrderAsync());
            RefreshCommand = new Command(async () => await LoadOrderAsync());
        }

        public Chart QualityChart
        {
            get => _qualityChart;
            set
            {
                if (_qualityChart != value)
                {
                    _qualityChart = value;
                    OnPropertyChanged();
                }
            }
        }

        public ProductionOrder Order
        {
            get => _order;
            set
            {
                _order = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(HasQualityChecks));
            }
        }
        public bool HasQualityChecks => Order?.QualityChecks?.Count > 0;

        
        public bool IsLoading
        {
            get => _isLoading;
            set { _isLoading = value; OnPropertyChanged(); }
        }

        public ICommand ReportProductionCommand { get; }
        public ICommand AddQualityCheckCommand { get; }
        public ICommand StartOrderCommand { get; }
        public ICommand CompleteOrderCommand { get; }
        public ICommand RefreshCommand { get; }

        public async Task InitializeAsync(int orderId)
        {
            IsLoading = true;
            var order = await _dataService.GetProductionOrderAsync(orderId);
            Order = order;

            // Generate quality chart
            GenerateQualityChart();

            IsLoading = false;
        }

        private void GenerateQualityChart()
        {
            if (Order?.QualityChecks == null || Order.QualityChecks.Count == 0)
            {
                QualityChart = null; // Clear chart if no data
                return;
            }

            var passCount = Order.QualityChecks.Count(q => q.Result == QualityResult.Pass);
            var failCount = Order.QualityChecks.Count(q => q.Result == QualityResult.Fail);
            var pendingCount = Order.QualityChecks.Count(q => q.Result == QualityResult.Pending);

            var entries = new List<Entry>();

            if (passCount > 0)
            {
                entries.Add(new Entry(passCount)
                {
                    Label = "Pass",
                    ValueLabel = passCount.ToString(),
                    Color = SKColor.Parse("#4CAF50"),
                    ValueLabelColor = SKColors.White
                });
            }

            if (failCount > 0)
            {
                entries.Add(new Entry(failCount)
                {
                    Label = "Fail",
                    ValueLabel = failCount.ToString(),
                    Color = SKColor.Parse("#F44336"),
                    ValueLabelColor = SKColors.White
                });
            }

            if (pendingCount > 0)
            {
                entries.Add(new Entry(pendingCount)
                {
                    Label = "Pending",
                    ValueLabel = pendingCount.ToString(),
                    Color = SKColor.Parse("#FF9800"),
                    ValueLabelColor = SKColors.White
                });
            }

            //QualityChart = new BarChart
            //{
            //    Entries = entries,
            //    BackgroundColor = SKColors.Transparent,
            //    LabelTextSize = 32,              // ← Reduced from 40
            //    ValueLabelTextSize = 36,         // ← Slightly larger for values
            //    LabelOrientation = Orientation.Horizontal,
            //    ValueLabelOrientation = Orientation.Horizontal,
            //    Margin = 30,                     // ← Increased margin
            //    MinValue = 0,
            //    IsAnimated = false               // ← Disable animation to prevent duplicate rendering
            //};
            QualityChart = new DonutChart
            {
                Entries = entries.ToArray(),  // Convert to array for immutability
                BackgroundColor = SKColors.Transparent,
                LabelTextSize = 34,
                LabelMode = LabelMode.RightOnly,
                GraphPosition = GraphPosition.Center,
                HoleRadius = 0.5f,
                IsAnimated = false  // CRITICAL: No animation to prevent overlap
            };


            // Force property change notification
            OnPropertyChanged(nameof(QualityChart));
        }
        private async Task LoadOrderAsync()
        {
            if (Order != null)
            {
                await InitializeAsync(Order.Id);
            }
        }

        private async Task ReportProductionAsync()
        {
            // This will be called from the page with user input
            // For now, we'll create a placeholder
            await Task.CompletedTask;
        }

        private async Task AddQualityCheckAsync()
        {
            // This will be called from the page
            await Task.CompletedTask;
        }

        public async Task AddQualityCheckResultAsync(string checkType, QualityResult result, string notes)
        {
            if (Order != null)
            {
                var check = new QualityCheck
                {
                    CheckType = checkType,
                    Result = result,
                    CheckDateTime = DateTime.Now,
                    Inspector = "Current User",
                    Notes = notes
                };

                await _dataService.AddQualityCheckAsync(Order.Id, check);

                // Step 1: Clear the chart completely
                QualityChart = null;

                // Step 2: Reload order data
                var updatedOrder = await _dataService.GetProductionOrderAsync(Order.Id);
                Order = updatedOrder;

                // Step 3: Wait a moment for UI to clear
                await Task.Delay(50);

                // Step 4: Regenerate chart with fresh data
                GenerateQualityChart();
            }
        }
        private async Task StartOrderAsync()
        {
            if (Order != null && Order.Status == OrderStatus.Pending)
            {
                Order.Status = OrderStatus.InProgress;
                Order.ActualStartDate = DateTime.Now;
                await _dataService.UpdateProductionOrderAsync(Order);
                OnPropertyChanged(nameof(Order));
            }
        }

        private async Task CompleteOrderAsync()
        {
            if (Order != null && Order.Status == OrderStatus.InProgress)
            {
                bool confirm = await Application.Current.MainPage.DisplayAlert(
            "Complete Order",
            $"Are you sure you want to complete order {Order.OrderNumber}?\n\n" +
            $"Produced: {Order.QuantityProduced} / {Order.QuantityOrdered}\n" +
            $"This action cannot be undone.",
            "Complete",
            "Cancel");

                if (confirm)
                {
                    Order.Status = OrderStatus.Completed;
                    Order.ActualEndDate = DateTime.Now;
                    await _dataService.UpdateProductionOrderAsync(Order);
                    OnPropertyChanged(nameof(Order));

                    await Application.Current.MainPage.DisplayAlert(
                        "Success",
                        $"Order {Order.OrderNumber} has been completed!",
                        "OK");
                }
            }
        }

        public async Task ReportQuantitiesAsync(int produced, int rejected)
        {
            if (Order != null)
            {
                Order.QuantityProduced += produced;
                Order.QuantityRejected += rejected;
                
                // Auto-start order if not started
                if (Order.Status == OrderStatus.Pending)
                {
                    Order.Status = OrderStatus.InProgress;
                    Order.ActualStartDate = DateTime.Now;
                }
                
                // Auto-complete if target reached
                if (Order.QuantityProduced >= Order.QuantityOrdered)
                {
                    Order.Status = OrderStatus.Completed;
                    Order.ActualEndDate = DateTime.Now;
                }
                
                await _dataService.UpdateProductionOrderAsync(Order);
                OnPropertyChanged(nameof(Order));
            }
        }

        

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
