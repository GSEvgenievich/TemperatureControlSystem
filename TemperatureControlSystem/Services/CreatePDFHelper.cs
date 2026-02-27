using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using TemperatureControlSystem.Models;

namespace TemperatureControlSystem.Services;

public static class CreatePDFHelper
{
    static CreatePDFHelper()
    {
        QuestPDF.Settings.License = LicenseType.Community;
        QuestPDF.Settings.DocumentLayoutExceptionThreshold = 0;
    }

    public static byte[] GeneratePdfBytes(string title, string periodInfo, string summaryText,
        IEnumerable<object> data, string reportType)
    {
        try
        {
            var document = CreateReportDocument(title, periodInfo, summaryText, data, reportType);
            return document.GeneratePdf();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Ошибка создания PDF: {ex.Message}");
            throw;
        }
    }

    private static IDocument CreateReportDocument(string title, string periodInfo, string summaryText,
        IEnumerable<object> data, string reportType)
    {
        return Document.Create(container =>
        {
            container.Page(page =>
            {
                // Настройки страницы A4 с полями
                page.Size(PageSizes.A4);
                page.Margin(2, Unit.Centimetre);
                page.DefaultTextStyle(x => x
                    .FontSize(10)
                    .FontFamily("Times New Roman"));

                // Заголовок
                page.Header()
                    .Column(column =>
                    {
                        column.Item().AlignCenter().Text(title)
                            .FontSize(20)
                            .Bold()
                            .FontColor("#007ACC");

                        column.Item().AlignCenter().Text(periodInfo)
                            .FontSize(12)
                            .FontColor(Colors.Grey.Medium);
                    });

                // Содержимое
                page.Content()
                    .Column(column =>
                    {
                        column.Item().PaddingVertical(15)
                            .Element(x => CreateDataTable(x, data, reportType));

                        column.Item().PaddingTop(10)
                            .Element(x => CreateSummary(x, summaryText));
                    });
            });
        });
    }

    private static void CreateDataTable(IContainer container, IEnumerable<object> data, string reportType)
    {
        container.Table(table =>
        {
            // Настройки таблицы с границами
            table.ColumnsDefinition(columns =>
            {
                if (reportType == "journal")
                {
                    columns.ConstantColumn(60);   // Дата 
                    columns.ConstantColumn(45);   // Время
                    columns.RelativeColumn(3);    // Холодильник
                    columns.RelativeColumn(2.5f); // Локация
                    columns.ConstantColumn(40);   // Температура 
                    columns.ConstantColumn(60);   // Статус
                    columns.RelativeColumn(2.5f); // Кто измерил
                    columns.RelativeColumn(3);    // Примечание 
                }
                else if (reportType == "current")
                {
                    columns.RelativeColumn(3);    // Холодильник 
                    columns.RelativeColumn(2.5f); // Локация 
                    columns.ConstantColumn(60);   // Дата 
                    columns.ConstantColumn(45);   // Время 
                    columns.ConstantColumn(40);   // Температура
                    columns.RelativeColumn(3);    // Отклонение 
                    columns.RelativeColumn(2.5f); // Кто измерил 
                }
                else if (reportType == "refrigerator")
                {
                    columns.ConstantColumn(60);   // Дата 
                    columns.ConstantColumn(45);   // Время 
                    columns.ConstantColumn(40);   // Температура 
                    columns.ConstantColumn(60);   // Статус
                    columns.RelativeColumn(3);    // Кто измерил
                    columns.RelativeColumn(4);    // Примечание 
                }
            });

            // Заголовки таблицы 
            table.Header(header =>
            {
                if (reportType == "journal")
                {
                    header.Cell().Background("#007ACC").Border(1).BorderColor("#005A9E").Padding(5)
                        .AlignCenter().Text("Дата").FontColor(Colors.White).Bold().FontSize(10);
                    header.Cell().Background("#007ACC").Border(1).BorderColor("#005A9E").Padding(5)
                        .AlignCenter().Text("Время").FontColor(Colors.White).Bold().FontSize(10);
                    header.Cell().Background("#007ACC").Border(1).BorderColor("#005A9E").Padding(5)
                        .AlignCenter().Text("Холодильник").FontColor(Colors.White).Bold().FontSize(10);
                    header.Cell().Background("#007ACC").Border(1).BorderColor("#005A9E").Padding(5)
                        .AlignCenter().Text("Локация").FontColor(Colors.White).Bold().FontSize(10);
                    header.Cell().Background("#007ACC").Border(1).BorderColor("#005A9E").Padding(5)
                        .AlignCenter().Text("t°C").FontColor(Colors.White).Bold().FontSize(10);
                    header.Cell().Background("#007ACC").Border(1).BorderColor("#005A9E").Padding(5)
                        .AlignCenter().Text("Статус").FontColor(Colors.White).Bold().FontSize(10);
                    header.Cell().Background("#007ACC").Border(1).BorderColor("#005A9E").Padding(5)
                        .AlignCenter().Text("Кто измерил").FontColor(Colors.White).Bold().FontSize(10);
                    header.Cell().Background("#007ACC").Border(1).BorderColor("#005A9E").Padding(5)
                        .AlignCenter().Text("Примечание").FontColor(Colors.White).Bold().FontSize(10);
                }
                else if (reportType == "current")
                {
                    header.Cell().Background("#007ACC").Border(1).BorderColor("#005A9E").Padding(5)
                        .AlignCenter().Text("Холодильник").FontColor(Colors.White).Bold().FontSize(10);
                    header.Cell().Background("#007ACC").Border(1).BorderColor("#005A9E").Padding(5)
                        .AlignCenter().Text("Локация").FontColor(Colors.White).Bold().FontSize(10);
                    header.Cell().Background("#007ACC").Border(1).BorderColor("#005A9E").Padding(5)
                        .AlignCenter().Text("Дата").FontColor(Colors.White).Bold().FontSize(10);
                    header.Cell().Background("#007ACC").Border(1).BorderColor("#005A9E").Padding(5)
                        .AlignCenter().Text("Время").FontColor(Colors.White).Bold().FontSize(10);
                    header.Cell().Background("#007ACC").Border(1).BorderColor("#005A9E").Padding(5)
                        .AlignCenter().Text("t°C").FontColor(Colors.White).Bold().FontSize(10);
                    header.Cell().Background("#007ACC").Border(1).BorderColor("#005A9E").Padding(5)
                        .AlignCenter().Text("Отклонение").FontColor(Colors.White).Bold().FontSize(10);
                    header.Cell().Background("#007ACC").Border(1).BorderColor("#005A9E").Padding(5)
                        .AlignCenter().Text("Кто измерил").FontColor(Colors.White).Bold().FontSize(10);
                }
                else if (reportType == "refrigerator")
                {
                    header.Cell().Background("#007ACC").Border(1).BorderColor("#005A9E").Padding(5)
                        .AlignCenter().Text("Дата").FontColor(Colors.White).Bold().FontSize(10);
                    header.Cell().Background("#007ACC").Border(1).BorderColor("#005A9E").Padding(5)
                        .AlignCenter().Text("Время").FontColor(Colors.White).Bold().FontSize(10);
                    header.Cell().Background("#007ACC").Border(1).BorderColor("#005A9E").Padding(5)
                        .AlignCenter().Text("t°C").FontColor(Colors.White).Bold().FontSize(10);
                    header.Cell().Background("#007ACC").Border(1).BorderColor("#005A9E").Padding(5)
                        .AlignCenter().Text("Статус").FontColor(Colors.White).Bold().FontSize(10);
                    header.Cell().Background("#007ACC").Border(1).BorderColor("#005A9E").Padding(5)
                        .AlignCenter().Text("Кто измерил").FontColor(Colors.White).Bold().FontSize(10);
                    header.Cell().Background("#007ACC").Border(1).BorderColor("#005A9E").Padding(5)
                        .AlignCenter().Text("Примечание").FontColor(Colors.White).Bold().FontSize(10);
                }
            });

            // Данные
            if (reportType == "journal")
            {
                foreach (var item in data.OfType<ReportJournalItem>())
                {
                    var bgColor = item.IsNormal ? "#E8F5E8" : "#FFEBEE";

                    var date = item.MeasurementDate.ToString("dd.MM.yyyy");
                    var time = item.MeasurementDate.ToString("HH:mm");

                    table.Cell().Background(bgColor).Border(1).BorderColor(Colors.Grey.Lighten2).Padding(3).AlignCenter().Text(date);
                    table.Cell().Background(bgColor).Border(1).BorderColor(Colors.Grey.Lighten2).Padding(3).AlignCenter().Text(time);
                    table.Cell().Background(bgColor).Border(1).BorderColor(Colors.Grey.Lighten2).Padding(3).Text(item.RefrigeratorName ?? "");
                    table.Cell().Background(bgColor).Border(1).BorderColor(Colors.Grey.Lighten2).Padding(3).Text(item.LocationName ?? "");
                    table.Cell().Background(bgColor).Border(1).BorderColor(Colors.Grey.Lighten2).Padding(3).AlignCenter().Text($"{item.Temperature:F1}°C");
                    table.Cell().Background(bgColor).Border(1).BorderColor(Colors.Grey.Lighten2).Padding(3).AlignCenter().Text(item.StatusText ?? "");
                    table.Cell().Background(bgColor).Border(1).BorderColor(Colors.Grey.Lighten2).Padding(3).Text(item.UserFullName ?? "");
                    table.Cell().Background(bgColor).Border(1).BorderColor(Colors.Grey.Lighten2).Padding(3).Text(item.Notes ?? "");
                }
            }
            else if (reportType == "current")
            {
                foreach (var item in data.OfType<CurrentViolationItem>())
                {
                    var date = item.MeasurementDate.ToString("dd.MM.yyyy");
                    var time = item.MeasurementDate.ToString("HH:mm");

                    table.Cell().Background("#FFEBEE").Border(1).BorderColor(Colors.Grey.Lighten2).Padding(3).Text(item.RefrigeratorName ?? "");
                    table.Cell().Background("#FFEBEE").Border(1).BorderColor(Colors.Grey.Lighten2).Padding(3).Text(item.LocationName ?? "");
                    table.Cell().Background("#FFEBEE").Border(1).BorderColor(Colors.Grey.Lighten2).Padding(3).AlignCenter().Text(date);
                    table.Cell().Background("#FFEBEE").Border(1).BorderColor(Colors.Grey.Lighten2).Padding(3).AlignCenter().Text(time);
                    table.Cell().Background("#FFEBEE").Border(1).BorderColor(Colors.Grey.Lighten2).Padding(3).AlignCenter().Text($"{item.Temperature:F1}°C");
                    table.Cell().Background("#FFEBEE").Border(1).BorderColor(Colors.Grey.Lighten2).Padding(3).Text($"{item.Deviation} (норма: {item.MinNormal}°C-{item.MaxNormal}°C)");
                    table.Cell().Background("#FFEBEE").Border(1).BorderColor(Colors.Grey.Lighten2).Padding(3).Text(item.UserFullName ?? "");
                }
            }
            else if (reportType == "refrigerator")
            {
                foreach (var item in data.OfType<ReportJournalItem>())
                {
                    var bgColor = item.IsNormal ? "#E8F5E8" : "#FFEBEE";
                    var date = item.MeasurementDate.ToString("dd.MM.yyyy");
                    var time = item.MeasurementDate.ToString("HH:mm");

                    table.Cell().Background(bgColor).Border(1).BorderColor(Colors.Grey.Lighten2).Padding(3).AlignCenter().Text(date);
                    table.Cell().Background(bgColor).Border(1).BorderColor(Colors.Grey.Lighten2).Padding(3).AlignCenter().Text(time);
                    table.Cell().Background(bgColor).Border(1).BorderColor(Colors.Grey.Lighten2).Padding(3).AlignCenter().Text($"{item.Temperature:F1}°C");
                    table.Cell().Background(bgColor).Border(1).BorderColor(Colors.Grey.Lighten2).Padding(3).AlignCenter().Text(item.StatusText ?? "");
                    table.Cell().Background(bgColor).Border(1).BorderColor(Colors.Grey.Lighten2).Padding(3).Text(item.UserFullName ?? "");
                    table.Cell().Background(bgColor).Border(1).BorderColor(Colors.Grey.Lighten2).Padding(3).Text(item.Notes ?? "");
                }
            }
        });
    }

    private static void CreateSummary(IContainer container, string summaryText)
    {
        container
            .Background("#F0F0F0")
            .Border(1)
            .BorderColor(Colors.Grey.Lighten2)
            .Padding(10)
            .Column(column =>
            {
                column.Item().Text("Итоговая информация")
                    .FontSize(11)
                    .Bold()
                    .FontColor("#333333");

                column.Item().PaddingTop(5).Text(summaryText)
                    .FontSize(10)
                    .FontColor("#666666");
            });
    }
}