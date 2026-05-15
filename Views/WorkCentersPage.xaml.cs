using MAMiniMES.ViewModels;

namespace MAMiniMES.Views
{
    public partial class WorkCentersPage : ContentPage
    {
        public WorkCentersPage()
        {
            InitializeComponent();

            if (BindingContext == null)
            {
                BindingContext = new WorkCentersViewModel();
            }
        }
    }
}