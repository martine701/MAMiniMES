using MAMiniMES.Models;
using MAMiniMES.ViewModels;
using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Core;
using MAMiniMES.Services;
using System.Linq;

namespace MAMiniMES.Views
{
    [QueryProperty(nameof(OrderId), nameof(OrderId))]
    public partial class ProductionOrderDetailPage : ContentPage
    {
        private ProductionOrderDetailViewModel _viewModel;
        private MESDataService _dataService;

        public ProductionOrderDetailPage()
        {
            InitializeComponent();
            _viewModel = new ProductionOrderDetailViewModel();
            _dataService = new MESDataService();
            BindingContext = _viewModel;
        }

        public string OrderId
        {
            set
            {
                if (int.TryParse(value, out int orderId))
                {
                    Task.Run(async () => await _viewModel.InitializeAsync(orderId));
                }
            }
        }

        private async void OnChangeOperatorClicked(object sender, EventArgs e)
        {
            try
            {
                
                var operators = await _dataService.GetOperatorsAsync();
                var operatorNames = operators.Select(o => o.Name).ToArray();

                string selected = await DisplayActionSheet(
                    "Select Operator",
                    "Cancel",
                    null,
                    operatorNames);

                if (selected != "Cancel" && selected != null)
                {
                    // Extract operator name (remove skill level)
                    var operatorName = selected.Split('(')[0].Trim();

                    // Update the order
                    _viewModel.Order.AssignedOperator = operatorName;
                    await _dataService.UpdateProductionOrderAsync(_viewModel.Order);

                    // Show confirmation with haptic feedback
                    HapticFeedback.Default.Perform(HapticFeedbackType.Click);

                    await DisplayAlert("✅ Operator Changed",
                        $"Order {_viewModel.Order.OrderNumber} is now assigned to {operatorName}",
                        "OK");

                    // Refresh to update UI
                    await _viewModel.InitializeAsync(_viewModel.Order.Id);
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error",
                            $"Failed to change operator: {ex.Message}",
                            "OK");
            }
            
        }

        private async void OnShareOrderClicked(object sender, EventArgs e)
        {
            var order = _viewModel.Order;

            string reportText = $@"
PRODUCTION ORDER REPORT
========================
Order: {order.OrderNumber}
Product: {order.ProductName} ({order.ProductCode})
Status: {order.Status}

PROGRESS:
Ordered: {order.QuantityOrdered}
Produced: {order.QuantityProduced}
Rejected: {order.QuantityRejected}
Yield: {order.YieldRate:F1}%

TIMELINE:
Planned Start: {order.PlannedStartDate:g}
Actual Start: {order.ActualStartDate:g}
Est. Completion: {order.EstimatedCompletionTime:g}

Generated: {DateTime.Now:g}
";

            await Share.Default.RequestAsync(new ShareTextRequest
            {
                Text = reportText,
                Title = $"Order {order.OrderNumber} Report"
            });
        }

        private async void OnReportProductionClicked(object sender, EventArgs e)
        {
            HapticFeedback.Default.Perform(HapticFeedbackType.Click);
            string producedInput = await DisplayPromptAsync(
                "Report Production",
                "Enter quantity produced:",
                "OK",
                "Cancel",
                "0",
                keyboard: Keyboard.Numeric);

            if (!string.IsNullOrEmpty(producedInput) && int.TryParse(producedInput, out int produced))
            {
                // Validation
                if (produced < 0)
                {
                    await DisplayAlert("Invalid Input", "Quantity cannot be negative", "OK");
                    return;
                }

                if (produced > 10000)
                {
                    bool confirm = await DisplayAlert(
                        "Large Quantity",
                        $"You entered {produced} units. Is this correct?",
                        "Yes",
                        "No");
                    if (!confirm) return;
                }
                string rejectedInput = await DisplayPromptAsync(
                    "Report Production",
                    "Enter quantity rejected:",
                    "OK",
                    "Cancel",
                    "0",
                    keyboard: Keyboard.Numeric);

                if (int.TryParse(rejectedInput, out int rejected))
                {
                    if (rejected < 0)
                    {
                        await DisplayAlert("Invalid Input", "Rejected quantity cannot be negative", "OK");
                        return;
                    }

                    if (rejected > produced)
                    {
                        await DisplayAlert("Invalid Input", "Rejected quantity cannot exceed produced quantity", "OK");
                        return;
                    }
                    try
                    {
                        await _viewModel.ReportQuantitiesAsync(produced, rejected);
                        var toast = Toast.Make("Production reported successfully", ToastDuration.Short);
                        await toast.Show();
                    }
                    catch (Exception ex)
                    {
                        await DisplayAlert("Error", $"Failed to report production: {ex.Message}", "OK");
                    }
                }
            }
        }

        private async void OnQuickReportClicked(object sender, EventArgs e)
        {
            // Add haptic feedback
            HapticFeedback.Default.Perform(HapticFeedbackType.Click);

            // Quick buttons for common quantities
            string result = await DisplayActionSheet(
                "Quick Production Report",
                "Cancel",
                null,
                "✅ 10 units",
                "✅ 25 units",
                "✅ 50 units",
                "✅ 100 units",
                "✏️ Custom...");

            if (result == "Cancel" || result == null)
                return;

            int quantity = 0;

            if (result == "✏️ Custom...")
            {
                // Use the existing detailed method
                OnReportProductionClicked(sender, e);
                return;
            }
            else
            {
                // Extract the number from the selection
                var parts = result.Split(' ');
                if (parts.Length >= 2 && int.TryParse(parts[1], out quantity))
                {
                    // Quick report with zero rejects
                    await _viewModel.ReportQuantitiesAsync(quantity, 0);

                    await DisplayAlert("✅ Success",
                        $"Quick Report Completed!\n\n" +
                        $"📊 Produced: {quantity}\n" +
                        $"✅ All parts good (0 rejected)",
                        "OK");
                }
            }
        }

        private async void OnAddQualityCheckClicked(object sender, EventArgs e)
        {
            string checkType = await DisplayPromptAsync(
                "Quality Check",
                "Enter check type (e.g., Dimensional, Visual):",
                "Next",
                "Cancel",
                "Dimensional Check");

            if (!string.IsNullOrEmpty(checkType))
            {
                string resultChoice = await DisplayActionSheet(
                    "Check Result",
                    "Cancel",
                    null,
                    "Pass",
                    "Fail",
                    "Pending");

                if (resultChoice != "Cancel" && resultChoice != null)
                {
                    QualityResult result = resultChoice switch
                    {
                        "Pass" => QualityResult.Pass,
                        "Fail" => QualityResult.Fail,
                        _ => QualityResult.Pending
                    };

                    string notes = await DisplayPromptAsync(
                        "Quality Check",
                        "Enter notes (optional):",
                        "Submit",
                        "Cancel",
                        "");

                    await _viewModel.AddQualityCheckResultAsync(checkType, result, notes ?? "");
                    await DisplayAlert("Success", $"Quality check '{checkType}' recorded as {resultChoice}", "OK");
                }
            }
        }

        private async void OnExportPdfClicked(object sender, EventArgs e)
        {
            try
            {
                HapticFeedback.Default.Perform(HapticFeedbackType.Click);

                // Ask user what they want to do
                string action = await DisplayActionSheet(
                    "Export PDF",
                    "Cancel",
                    null,
                    "📖 View PDF",
                    "📤 Share PDF");

                if (action == "Cancel") return;

                // Show loading
                IsBusy = true;

                var pdfService = new PdfExportService();
                var filePath = await pdfService.ExportProductionOrderToPdfAsync(_viewModel.Order);

                IsBusy = false;


                if (action == "📖 View PDF")
                {
                    // Open the PDF with default viewer
                    await Launcher.OpenAsync(new OpenFileRequest
                    {
                        File = new ReadOnlyFile(filePath),
                        Title = $"Production Order {_viewModel.Order.OrderNumber}"
                    });
                }
                else if (action == "📤 Share PDF")
                {
                    // Share the PDF
                    await Share.Default.RequestAsync(new ShareFileRequest
                    {
                        Title = $"Production Order {_viewModel.Order.OrderNumber}",
                        File = new ShareFile(filePath)
                    });
                }

                await DisplayAlert("✅ Success",
                    "PDF generated successfully!",
                    "OK");
            }
            catch (Exception ex)
            {
                await DisplayAlert("❌ Error",
                    $"Failed to export PDF:\n{ex.Message}",
                    "OK");
            }
        }

        private async void OnExportExcelClicked(object sender, EventArgs e)
        {
            try
            {
                HapticFeedback.Default.Perform(HapticFeedbackType.Click);

                // Ask user what they want to do
                string action = await DisplayActionSheet(
                    "Export Excel",
                    "Cancel",
                    null,
                    "📊 View Excel",
                    "📤 Share Excel");

                if (action == "Cancel") return;

                var excelService = new ExcelExportService();
                var filePath = await excelService.ExportProductionOrderToExcelAsync(_viewModel.Order);

                if (action == "📊 View Excel")
                {
                    // Open the Excel file with default viewer
                    await Launcher.OpenAsync(new OpenFileRequest
                    {
                        File = new ReadOnlyFile(filePath),
                        Title = $"Production Order {_viewModel.Order.OrderNumber}"
                    });
                }
                else if (action == "📤 Share Excel")
                {
                    // Share the Excel file
                    await Share.Default.RequestAsync(new ShareFileRequest
                    {
                        Title = $"Production Order {_viewModel.Order.OrderNumber}",
                        File = new ShareFile(filePath)
                    });

                    await DisplayAlert("✅ Success",
                        "Excel file generated and ready to share!",
                        "OK");
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("❌ Error",
                    $"Failed to export Excel:\n{ex.Message}",
                    "OK");
            }
        }
    }
}