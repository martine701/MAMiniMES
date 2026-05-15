using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using MAMiniMES.Models;
using System;
using System.IO;
using System.Threading.Tasks;

namespace MAMiniMES.Services
{
    public class PdfExportService
    {
        public async Task<string> ExportProductionOrderToPdfAsync(ProductionOrder order)
        {
            // Set license (free for development/testing)
            QuestPDF.Settings.License = LicenseType.Community;

            // Generate PDF file path
            var fileName = $"ProductionOrder_{order.OrderNumber}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";
            var filePath = Path.Combine(FileSystem.CacheDirectory, fileName);

            // Create the PDF document
            Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.PageColor(QuestPDF.Helpers.Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(11));

                    // Header
                    page.Header()
                        .Height(100)
                        .Background(QuestPDF.Helpers.Colors.Blue.Medium)
                        .Padding(20)
                        .AlignCenter()
                        .AlignMiddle()
                        .Column(column =>
                        {
                            column.Item().Text("PRODUCTION ORDER REPORT")
                                .FontSize(24)
                                .FontColor(QuestPDF.Helpers.Colors.White)
                                .Bold();
                            column.Item().Text($"Order: {order.OrderNumber}")
                                .FontSize(16)
                                .FontColor(QuestPDF.Helpers.Colors.White);
                        });

                    // Content
                    page.Content()
                        .PaddingVertical(1, Unit.Centimetre)
                        .Column(column =>
                        {
                            column.Spacing(15);

                            // Order Information Section
                            column.Item().Element(container => SectionTitle(container, "Order Information"));
                            column.Item().Table(table =>
                            {
                                table.ColumnsDefinition(columns =>
                                {
                                    columns.ConstantColumn(150);
                                    columns.RelativeColumn();
                                });

                                AddTableRow(table, "Order Number:", order.OrderNumber);
                                AddTableRow(table, "Product Name:", order.ProductName);
                                AddTableRow(table, "Product Code:", order.ProductCode);
                                AddTableRow(table, "Status:", order.Status.ToString());
                                AddTableRow(table, "Priority:", order.Priority.ToString());
                                AddTableRow(table, "Work Center:", order.WorkCenter);
                                AddTableRow(table, "Assigned Operator:", order.AssignedOperator);
                            });

                            // Production Statistics Section
                            column.Item().Element(container => SectionTitle(container, "Production Statistics"));
                            column.Item().Table(table =>
                            {
                                table.ColumnsDefinition(columns =>
                                {
                                    columns.ConstantColumn(150);
                                    columns.RelativeColumn();
                                });

                                AddTableRow(table, "Quantity Ordered:", order.QuantityOrdered.ToString());
                                AddTableRow(table, "Quantity Produced:", order.QuantityProduced.ToString());
                                AddTableRow(table, "Quantity Rejected:", order.QuantityRejected.ToString());
                                AddTableRow(table, "Good Parts:", order.QuantityGood.ToString());
                                AddTableRow(table, "Yield Rate:", $"{order.YieldRate:F2}%");
                                AddTableRow(table, "Completion:", $"{order.CompletionPercentage:F1}%");
                                AddTableRow(table, "Production Rate:", $"{order.ProductionRate:F0} units/hr");
                                AddTableRow(table, "Avg Cycle Time:", $"{order.AverageCycleTime:F1} min");
                            });

                            // Timeline Section
                            column.Item().Element(container => SectionTitle(container, "Timeline"));
                            column.Item().Table(table =>
                            {
                                table.ColumnsDefinition(columns =>
                                {
                                    columns.ConstantColumn(150);
                                    columns.RelativeColumn();
                                });

                                AddTableRow(table, "Planned Start:", order.PlannedStartDate.ToString("g"));
                                AddTableRow(table, "Planned End:", order.PlannedEndDate.ToString("g"));
                                AddTableRow(table, "Actual Start:", order.ActualStartDate?.ToString("g") ?? "Not Started");
                                AddTableRow(table, "Actual End:", order.ActualEndDate?.ToString("g") ?? "In Progress");
                                AddTableRow(table, "Estimated Completion:", order.EstimatedCompletionTime?.ToString("g") ?? "N/A");
                            });

                            // Materials Section
                            if (order.Materials?.Count > 0)
                            {
                                column.Item().Element(container => SectionTitle(container, "Materials Consumed"));
                                column.Item().Table(table =>
                                {
                                    table.ColumnsDefinition(columns =>
                                    {
                                        columns.RelativeColumn(3);
                                        columns.RelativeColumn(2);
                                        columns.RelativeColumn(2);
                                        columns.RelativeColumn(2);
                                    });

                                    // Header
                                    table.Header(header =>
                                    {
                                        header.Cell().Background(QuestPDF.Helpers.Colors.Grey.Lighten2).Padding(5).Text("Material").Bold();
                                        header.Cell().Background(QuestPDF.Helpers.Colors.Grey.Lighten2).Padding(5).Text("Batch").Bold();
                                        header.Cell().Background(QuestPDF.Helpers.Colors.Grey.Lighten2).Padding(5).Text("Required").Bold();
                                        header.Cell().Background(QuestPDF.Helpers.Colors.Grey.Lighten2).Padding(5).Text("Consumed").Bold();
                                    });

                                    // Rows
                                    foreach (var material in order.Materials)
                                    {
                                        table.Cell().Padding(5).Text(material.MaterialName);
                                        table.Cell().Padding(5).Text(material.BatchNumber);
                                        table.Cell().Padding(5).Text($"{material.QuantityRequired} {material.Unit}");
                                        table.Cell().Padding(5).Text($"{material.QuantityConsumed} {material.Unit}");
                                    }
                                });
                            }

                            // Quality Checks Section
                            if (order.QualityChecks?.Count > 0)
                            {
                                column.Item().Element(container => SectionTitle(container, "Quality Checks"));
                                column.Item().Table(table =>
                                {
                                    table.ColumnsDefinition(columns =>
                                    {
                                        columns.RelativeColumn(3);
                                        columns.RelativeColumn(2);
                                        columns.RelativeColumn(2);
                                        columns.RelativeColumn(2);
                                    });

                                    // Header
                                    table.Header(header =>
                                    {
                                        header.Cell().Background(QuestPDF.Helpers.Colors.Grey.Lighten2).Padding(5).Text("Check Type").Bold();
                                        header.Cell().Background(QuestPDF.Helpers.Colors.Grey.Lighten2).Padding(5).Text("Result").Bold();
                                        header.Cell().Background(QuestPDF.Helpers.Colors.Grey.Lighten2).Padding(5).Text("Inspector").Bold();
                                        header.Cell().Background(QuestPDF.Helpers.Colors.Grey.Lighten2).Padding(5).Text("Date/Time").Bold();
                                    });

                                    // Rows
                                    foreach (var check in order.QualityChecks)
                                    {
                                        table.Cell().Padding(5).Text(check.CheckType);
                                        table.Cell().Padding(5).Text(check.Result.ToString());
                                        table.Cell().Padding(5).Text(check.Inspector);
                                        table.Cell().Padding(5).Text(check.CheckDateTime.ToString("g"));
                                    }
                                });
                            }
                        });

                    // Footer
                    page.Footer()
                        .AlignCenter()
                        .Text(x =>
                        {
                            x.Span("Generated: ");
                            x.Span(DateTime.Now.ToString("g")).Bold();
                            x.Span(" | Page ");
                            x.CurrentPageNumber();
                            x.Span(" of ");
                            x.TotalPages();
                        });
                });
            })
            .GeneratePdf(filePath);

            return filePath;
        }

        private void SectionTitle(QuestPDF.Infrastructure.IContainer container, string title)
        {
            container
                .BorderBottom(2)
                .BorderColor(QuestPDF.Helpers.Colors.Blue.Medium)
                .PaddingBottom(5)
                .Text(title)
                .FontSize(16)
                .Bold();
        }

        private void AddTableRow(TableDescriptor table, string label, string value)
        {
            table.Cell().Padding(5).Text(label).Bold();
            table.Cell().Padding(5).Text(value);
        }
    }
}
