using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Input;
using MAMiniMES.Models;
using MAMiniMES.Services;
using MAMiniMES.Views;
using Microcharts;
using SkiaSharp;
using Entry = Microcharts.ChartEntry;

namespace MAMiniMES.ViewModels
{
    public class DashboardViewModel : INotifyPropertyChanged
    {
        private readonly MESDataService _dataService;
        private ObservableCollection<WorkCenter> _workCenters;
        private int _activeOrdersCount;
        private double _averageOEE;
        private int _totalProducedToday;
        private double _averageYield;
        private bool _isRefreshing;
        private DateTime _currentDateTime = DateTime.Now;
        private string _currentShift;
        private System.Threading.Timer _timer;
        private int _lateOrdersCount;
        private Chart _productionChart;
        private Chart _oeeChart;
        private bool _isLoading = false;

        public Chart ProductionChart
        {
            get => _productionChart;
            set
            {
                if (_productionChart != value)  // ← Check if different
                {                    
                    _productionChart = value;
                    OnPropertyChanged();
                }
            }
        }

        public Chart OeeChart
        {
            get => _oeeChart;
            set
            {
                if (_oeeChart != value)  // ← Check if different
                {
                    _oeeChart = value;
                    OnPropertyChanged();
                }
            }
        }
        public int LateOrdersCount
        {
            get => _lateOrdersCount;
            set { _lateOrdersCount = value; OnPropertyChanged(); OnPropertyChanged(nameof(HasLateOrders)); }
        }

        public bool HasLateOrders => LateOrdersCount > 0;
        public DateTime CurrentDateTime
        {
            get => _currentDateTime;
            set { _currentDateTime = value; OnPropertyChanged(); OnPropertyChanged(nameof(CurrentShift)); }
        }

        public string CurrentShift
        {
            get
            {
                var hour = CurrentDateTime.Hour;
                if (hour >= 6 && hour < 14) return "Day Shift (6:00 - 14:00)";
                if (hour >= 14 && hour < 22) return "Evening Shift (14:00 - 22:00)";
                return "Night Shift (22:00 - 6:00)";
            }
        }
        public DashboardViewModel()
        {
            
            _dataService = new MESDataService();
            RefreshCommand = new Command(
                                            execute: async () => await LoadDataAsync(),
                                            canExecute: () => !_isLoading);
            ManualRefreshCommand = new Command(async () => await LoadDataAsync(), () => !_isLoading);

            NavigateToOrdersCommand = new Command(async () => await NavigateToOrdersAsync());
            NavigateToWorkCentersCommand = new Command(async () => await NavigateToWorkCentersAsync());

            // Start timer to update clock every second
            _timer = new System.Threading.Timer(_ =>
            {
                CurrentDateTime = DateTime.Now;
            }, null, TimeSpan.Zero, TimeSpan.FromSeconds(1));

            Task.Run(async () => await LoadDataAsync());            
        }

        public ObservableCollection<WorkCenter> WorkCenters
        {
            get => _workCenters;
            set { _workCenters = value; OnPropertyChanged(); }
        }

        public int ActiveOrdersCount
        {
            get => _activeOrdersCount;
            set { _activeOrdersCount = value; OnPropertyChanged(); }
        }

        public double AverageOEE
        {
            get => _averageOEE;
            set { _averageOEE = value; OnPropertyChanged(); }
        }

        public int TotalProducedToday
        {
            get => _totalProducedToday;
            set { _totalProducedToday = value; OnPropertyChanged(); }
        }

        public double AverageYield
        {
            get => _averageYield;
            set { _averageYield = value; OnPropertyChanged(); }
        }

        public bool IsRefreshing
        {
            get => _isRefreshing;
            set { _isRefreshing = value; OnPropertyChanged(); }
        }

        public ICommand RefreshCommand { get; }
        public ICommand ManualRefreshCommand { get; }
        public ICommand NavigateToOrdersCommand { get; }
        public ICommand NavigateToWorkCentersCommand { get; }

        private async Task LoadDataAsync()
        {
            _isLoading = true;
            ((Command)RefreshCommand).ChangeCanExecute();  // ← Update button state

            IsRefreshing = true;
            try
            {
                var orders = await _dataService.GetProductionOrdersAsync();
                var workCenters = await _dataService.GetWorkCentersAsync();

                WorkCenters = new ObservableCollection<WorkCenter>(workCenters);

                ActiveOrdersCount = orders.Count(o => o.Status == OrderStatus.InProgress);
                AverageOEE = workCenters.Average(wc => wc.OEE);
                TotalProducedToday = orders.Where(o => o.ActualStartDate?.Date == DateTime.Today).Sum(o => o.QuantityProduced);
                AverageYield = orders.Where(o => o.QuantityProduced > 0).Average(o => o.YieldRate);

                // Calculate late orders
                LateOrdersCount = orders.Count(o =>
                    o.Status != OrderStatus.Completed &&
                    o.PlannedEndDate < DateTime.Now);

                // Generate charts
                ClearCharts();
                GenerateProductionChart();
                GenerateOeeChart(workCenters);
            }             
            finally
            {
                IsRefreshing = false;
                _isLoading = false;
                ((Command)RefreshCommand).ChangeCanExecute();
            }
        }


        private void GenerateProductionChart()
        {
            ProductionChart = null;
            // Simulate production data for last 7 days
            var entries = new List<Entry>();
            var random = new Random();

            for (int i = 6; i >= 0; i--)
            {
                var date = DateTime.Today.AddDays(-i);
                var production = random.Next(800, 1200);

                entries.Add(new Entry(production)
                {
                    Label = date.ToString("MMM dd"),
                    //ValueLabel = production.ToString(),
                    Color = SKColor.Parse("#2196F3"),
                    ValueLabelColor = SKColor.Parse("#2196F3")
                });
            }

            ProductionChart = new LineChart
            {
                Entries = entries,
                LineMode = LineMode.Straight,
                LineSize = 4,
                PointMode = PointMode.Circle,
                PointSize = 18,
                BackgroundColor = SKColors.Transparent,
                LabelTextSize = 30,
                ValueLabelTextSize = 30,
                LabelOrientation = Orientation.Horizontal,
                ValueLabelOrientation = Orientation.Horizontal
            };
        }

        public void ClearCharts()
        {
            ProductionChart = null;
            OeeChart = null;
        }

        private void GenerateOeeChart(List<WorkCenter> workCenters)
        {
            var avgAvailability = workCenters.Average(wc => wc.Availability);
            var avgPerformance = workCenters.Average(wc => wc.Performance);
            var avgQuality = workCenters.Average(wc => wc.Quality);

            var entries = new[]
            {
            new Entry((float)avgAvailability)
            {
                Label = "Availability",
                ValueLabel = $"{avgAvailability:F0}%",
                Color = SKColor.Parse("#4CAF50"),
                ValueLabelColor = SKColor.Parse("#4CAF50")
            },
            new Entry((float)avgPerformance)
            {
                Label = "Performance",
                ValueLabel = $"{avgPerformance:F0}%",
                Color = SKColor.Parse("#2196F3"),
                ValueLabelColor = SKColor.Parse("#2196F3")
            },
            new Entry((float)avgQuality)
            {
                Label = "Quality",
                ValueLabel = $"{avgQuality:F0}%",
                Color = SKColor.Parse("#FF9800"),
                ValueLabelColor = SKColor.Parse("#FF9800")
            }
        };

            OeeChart = new DonutChart
            {
                Entries = entries,
                BackgroundColor = SKColors.Transparent,
                LabelTextSize = 36,  // ← Reduced from 40
                GraphPosition = GraphPosition.Center,
                HoleRadius = 0.5f                
            };
        }
        private async Task NavigateToOrdersAsync()
        {
            await Shell.Current.GoToAsync(nameof(ProductionOrdersPage));
        }

        private async Task NavigateToWorkCentersAsync()
        {
            await Shell.Current.GoToAsync("//WorkCentersPage");
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
