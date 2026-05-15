using ClosedXML.Excel;
using MAMiniMES.Models;
using System;
using System.IO;
using System.Threading.Tasks;

namespace MAMiniMES.Services
{
    public class ExcelExportService
    {
        public async Task<string> ExportProductionOrderToExcelAsync(ProductionOrder order)
        {
            return await Task.Run(() =>
            {
                // Generate Excel file path
                var fileName = $"ProductionOrder_{order.OrderNumber}_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
                var filePath = Path.Combine(FileSystem.CacheDirectory, fileName);

                // Create workbook
                using (var workbook = new XLWorkbook())
                {
                    // Add Summary Sheet
                    var summarySheet = workbook.Worksheets.Add("Order Summary");
                    CreateSummarySheet(summarySheet, order);

                    // Add Materials Sheet
                    if (order.Materials?.Count > 0)
                    {
                        var materialsSheet = workbook.Worksheets.Add("Materials");
                        CreateMaterialsSheet(materialsSheet, order);
                    }

                    // Add Quality Checks Sheet
                    if (order.QualityChecks?.Count > 0)
                    {
                        var qualitySheet = workbook.Worksheets.Add("Quality Checks");
                        CreateQualitySheet(qualitySheet, order);
                    }

                    // Save workbook
                    workbook.SaveAs(filePath);
                }

                return filePath;
            });
        }

        private void CreateSummarySheet(IXLWorksheet sheet, ProductionOrder order)
        {
            // Title
            sheet.Cell("A1").Value = "PRODUCTION ORDER REPORT";
            sheet.Cell("A1").Style.Font.FontSize = 18;
            sheet.Cell("A1").Style.Font.Bold = true;
            sheet.Range("A1:B1").Merge();

            sheet.Cell("A2").Value = $"Order: {order.OrderNumber}";
            sheet.Cell("A2").Style.Font.FontSize = 14;
            sheet.Cell("A2").Style.Font.Bold = true;
            sheet.Range("A2:B2").Merge();

            int row = 4;

            // Order Information Section
            AddSectionHeader(sheet, ref row, "ORDER INFORMATION");
            AddDataRow(sheet, ref row, "Order Number", order.OrderNumber);
            AddDataRow(sheet, ref row, "Product Name", order.ProductName);
            AddDataRow(sheet, ref row, "Product Code", order.ProductCode);
            AddDataRow(sheet, ref row, "Status", order.Status.ToString());
            AddDataRow(sheet, ref row, "Priority", order.Priority.ToString());
            AddDataRow(sheet, ref row, "Work Center", order.WorkCenter);
            AddDataRow(sheet, ref row, "Assigned Operator", order.AssignedOperator);

            row++; // Empty row

            // Production Statistics Section
            AddSectionHeader(sheet, ref row, "PRODUCTION STATISTICS");
            AddDataRow(sheet, ref row, "Quantity Ordered", order.QuantityOrdered.ToString());
            AddDataRow(sheet, ref row, "Quantity Produced", order.QuantityProduced.ToString());
            AddDataRow(sheet, ref row, "Quantity Rejected", order.QuantityRejected.ToString());
            AddDataRow(sheet, ref row, "Good Parts", order.QuantityGood.ToString());
            AddDataRow(sheet, ref row, "Yield Rate", $"{order.YieldRate:F2}%");
            AddDataRow(sheet, ref row, "Completion", $"{order.CompletionPercentage:F1}%");
            AddDataRow(sheet, ref row, "Remaining Quantity", order.RemainingQuantity.ToString());
            AddDataRow(sheet, ref row, "Production Rate", $"{order.ProductionRate:F0} units/hr");
            AddDataRow(sheet, ref row, "Avg Cycle Time", $"{order.AverageCycleTime:F1} min");

            row++; // Empty row

            // Timeline Section
            AddSectionHeader(sheet, ref row, "TIMELINE");
            AddDataRow(sheet, ref row, "Planned Start", order.PlannedStartDate.ToString("g"));
            AddDataRow(sheet, ref row, "Planned End", order.PlannedEndDate.ToString("g"));
            AddDataRow(sheet, ref row, "Actual Start", order.ActualStartDate?.ToString("g") ?? "Not Started");
            AddDataRow(sheet, ref row, "Actual End", order.ActualEndDate?.ToString("g") ?? "In Progress");
            AddDataRow(sheet, ref row, "Estimated Completion", order.EstimatedCompletionTime?.ToString("g") ?? "N/A");

            // Format columns
            sheet.Column("A").Width = 25;
            sheet.Column("B").Width = 30;
        }

        private void CreateMaterialsSheet(IXLWorksheet sheet, ProductionOrder order)
        {
            // Headers
            sheet.Cell("A1").Value = "Material Name";
            sheet.Cell("B1").Value = "Material Code";
            sheet.Cell("C1").Value = "Batch Number";
            sheet.Cell("D1").Value = "Required";
            sheet.Cell("E1").Value = "Consumed";
            sheet.Cell("F1").Value = "Unit";
            sheet.Cell("G1").Value = "Remaining %";

            // Style headers
            var headerRange = sheet.Range("A1:G1");
            headerRange.Style.Font.Bold = true;
            headerRange.Style.Fill.BackgroundColor = XLColor.LightBlue;
            headerRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thick;

            // Data
            int row = 2;
            foreach (var material in order.Materials)
            {
                sheet.Cell(row, 1).Value = material.MaterialName;
                sheet.Cell(row, 2).Value = material.MaterialCode;
                sheet.Cell(row, 3).Value = material.BatchNumber;
                sheet.Cell(row, 4).Value = material.QuantityRequired;
                sheet.Cell(row, 5).Value = material.QuantityConsumed;
                sheet.Cell(row, 6).Value = material.Unit;
                sheet.Cell(row, 7).Value = material.RemainingPercentage;
                sheet.Cell(row, 7).Style.NumberFormat.Format = "0.00\"%\"";
                
                // Highlight low stock
                if (material.IsLowStock)
                {
                    sheet.Range(row, 1, row, 7).Style.Fill.BackgroundColor = XLColor.LightPink;
                }
                
                row++;
            }

            // Auto-fit columns
            sheet.Columns().AdjustToContents();
        }

        private void CreateQualitySheet(IXLWorksheet sheet, ProductionOrder order)
        {
            // Headers
            sheet.Cell("A1").Value = "Check Type";
            sheet.Cell("B1").Value = "Result";
            sheet.Cell("C1").Value = "Inspector";
            sheet.Cell("D1").Value = "Date/Time";
            sheet.Cell("E1").Value = "Notes";

            // Style headers
            var headerRange = sheet.Range("A1:E1");
            headerRange.Style.Font.Bold = true;
            headerRange.Style.Fill.BackgroundColor = XLColor.LightGreen;
            headerRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thick;

            // Data
            int row = 2;
            foreach (var check in order.QualityChecks)
            {
                sheet.Cell(row, 1).Value = check.CheckType;
                sheet.Cell(row, 2).Value = check.Result.ToString();
                sheet.Cell(row, 3).Value = check.Inspector;
                sheet.Cell(row, 4).Value = check.CheckDateTime.ToString("g");
                sheet.Cell(row, 5).Value = check.Notes;

                // Color code results
                var resultCell = sheet.Cell(row, 2);
                switch (check.Result)
                {
                    case QualityResult.Pass:
                        resultCell.Style.Fill.BackgroundColor = XLColor.LightGreen;
                        break;
                    case QualityResult.Fail:
                        resultCell.Style.Fill.BackgroundColor = XLColor.LightPink;
                        break;
                    case QualityResult.Pending:
                        resultCell.Style.Fill.BackgroundColor = XLColor.LightYellow;
                        break;
                }

                row++;
            }

            // Auto-fit columns
            sheet.Columns().AdjustToContents();
        }

        private void AddSectionHeader(IXLWorksheet sheet, ref int row, string title)
        {
            sheet.Cell(row, 1).Value = title;
            sheet.Cell(row, 1).Style.Font.Bold = true;
            sheet.Cell(row, 1).Style.Font.FontSize = 12;
            sheet.Cell(row, 1).Style.Fill.BackgroundColor = XLColor.LightGray;
            sheet.Range(row, 1, row, 2).Merge();
            row++;
        }

        private void AddDataRow(IXLWorksheet sheet, ref int row, string label, string value)
        {
            sheet.Cell(row, 1).Value = label;
            sheet.Cell(row, 1).Style.Font.Bold = true;
            sheet.Cell(row, 2).Value = value;
            row++;
        }
    }
}
