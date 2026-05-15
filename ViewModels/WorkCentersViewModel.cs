using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Input;
using MAMiniMES.Models;
using MAMiniMES.Services;

namespace MAMiniMES.ViewModels
{
    public class WorkCentersViewModel : INotifyPropertyChanged
    {
        private readonly MESDataService _dataService;
        private ObservableCollection<WorkCenter> _workCenters;
        private bool _isRefreshing;

        public WorkCentersViewModel()
        {
            _dataService = new MESDataService();
            RefreshCommand = new Command(async () => await LoadWorkCentersAsync());
            Task.Run(async () => await LoadWorkCentersAsync());
        }

        public ObservableCollection<WorkCenter> WorkCenters
        {
            get => _workCenters;
            set { _workCenters = value; OnPropertyChanged(); }
        }

        public bool IsRefreshing
        {
            get => _isRefreshing;
            set { _isRefreshing = value; OnPropertyChanged(); }
        }

        public ICommand RefreshCommand { get; }

        private async Task LoadWorkCentersAsync()
        {
            IsRefreshing = true;
            var centers = await _dataService.GetWorkCentersAsync();
            WorkCenters = new ObservableCollection<WorkCenter>(centers);
            IsRefreshing = false;
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
