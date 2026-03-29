using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using EmploymentHelpSystem.Data;
using EmploymentHelpSystem.Models;
using OxyPlot;
using OxyPlot.Series;
using OxyPlot.Axes;
using ClosedXML.Excel;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;

// Псевдонимы для разрешения конфликта имён
using WordDocument = DocumentFormat.OpenXml.Wordprocessing.Document;
using PdfDocument = QuestPDF.Fluent.Document;

namespace EmploymentHelpSystem.Views
{
    public partial class StatisticsPage : Page
    {
        private readonly AppDbContext _context;
        public PlotModel StatusModel { get; set; }
        public PlotModel SpecialtyModel { get; set; }
        public PlotModel DynamicsModel { get; set; }

        public StatisticsPage()
        {
            InitializeComponent();
            _context = new AppDbContext();
            LoadFilters();
            LoadCharts();
            DataContext = this;
        }

        private void LoadFilters()
        {
            cmbSpecialty.ItemsSource = _context.Specialties.ToList();
            cmbSpecialty.DisplayMemberPath = "Name";
            cmbSpecialty.SelectedValuePath = "Id";
            cmbSpecialty.SelectedIndex = -1;

            var years = _context.Graduates.Select(g => g.GraduationYear).Distinct().OrderBy(y => y).ToList();
            cmbYear.ItemsSource = years;
            cmbYear.SelectedIndex = -1;
        }

        private void LoadCharts()
        {
            LoadStatusChart();
            LoadSpecialtyChart();
            LoadDynamicsChart();
        }

        private void LoadStatusChart()
        {
            var statusCounts = _context.Graduates.GroupBy(g => g.EmploymentStatus.Name)
                .Select(g => new { Status = g.Key, Count = g.Count() })
                .ToList();

            var model = new PlotModel { Title = "Статусы трудоустройства" };
            var series = new PieSeries();
            foreach (var item in statusCounts)
            {
                series.Slices.Add(new PieSlice(item.Status, item.Count));
            }
            model.Series.Add(series);
            StatusModel = model;
            plotStatus.Model = StatusModel;
        }

        private void LoadSpecialtyChart()
        {
            var specialtyCounts = _context.Graduates.GroupBy(g => g.Specialty.Name)
                .Select(g => new { Specialty = g.Key, Count = g.Count() })
                .ToList();

            var model = new PlotModel { Title = "Трудоустройство по специальностям" };

            // Категорийная ось (названия специальностей) – слева (горизонтальные столбцы)
            var categoryAxis = new CategoryAxis
            {
                Position = AxisPosition.Left,
                Title = "Специальность"
            };
            categoryAxis.Labels.AddRange(specialtyCounts.Select(x => x.Specialty));
            model.Axes.Add(categoryAxis);

            // Линейная ось (количество) – снизу
            model.Axes.Add(new LinearAxis
            {
                Position = AxisPosition.Bottom,
                Title = "Количество"
            });

            // Горизонтальные столбцы
            var series = new BarSeries
            {
                Title = "Выпускники",
                ItemsSource = specialtyCounts,
                ValueField = "Count"
                // LabelField не используется – категории берутся из оси
            };
            model.Series.Add(series);

            SpecialtyModel = model;
            plotSpecialty.Model = SpecialtyModel;
        }

        private void LoadDynamicsChart()
        {
            var dynamics = _context.Graduates
                .Where(g => g.EmploymentStatus.Name == "Трудоустроен")
                .GroupBy(g => g.GraduationYear)
                .Select(g => new { Year = g.Key, Count = g.Count() })
                .OrderBy(g => g.Year)
                .ToList();

            var model = new PlotModel { Title = "Динамика трудоустройства по годам" };
            var series = new LineSeries
            {
                Title = "Трудоустроенные",
                MarkerType = MarkerType.Circle,
                ItemsSource = dynamics,
                DataFieldX = "Year",
                DataFieldY = "Count"
            };
            model.Series.Add(series);
            model.Axes.Add(new LinearAxis { Position = AxisPosition.Bottom, Title = "Год" });
            model.Axes.Add(new LinearAxis { Position = AxisPosition.Left, Title = "Количество" });
            DynamicsModel = model;
            plotDynamics.Model = DynamicsModel;
        }

        private void CmbSpecialty_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbSpecialty.SelectedItem is Specialty specialty)
            {
                var filtered = _context.Graduates.Where(g => g.SpecialtyId == specialty.Id);
                UpdateChartsWithFilter(filtered);
            }
            else
            {
                LoadCharts();
            }
        }

        private void CmbYear_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbYear.SelectedItem is int year)
            {
                var filtered = _context.Graduates.Where(g => g.GraduationYear == year);
                UpdateChartsWithFilter(filtered);
            }
            else
            {
                LoadCharts();
            }
        }

        private void UpdateChartsWithFilter(IQueryable<Graduate> filtered)
        {
            // Обновляем круговую диаграмму статусов
            var statusCounts = filtered.GroupBy(g => g.EmploymentStatus.Name)
                .Select(g => new { Status = g.Key, Count = g.Count() }).ToList();
            StatusModel.Series.Clear();
            var pie = new PieSeries();
            foreach (var item in statusCounts)
                pie.Slices.Add(new PieSlice(item.Status, item.Count));
            StatusModel.Series.Add(pie);
            plotStatus.InvalidatePlot();

            // Обновляем столбчатую диаграмму специальностей
            var specialtyCounts = filtered.GroupBy(g => g.Specialty.Name)
                .Select(g => new { Specialty = g.Key, Count = g.Count() }).ToList();

            SpecialtyModel.Series.Clear();
            SpecialtyModel.Axes.Clear();

            var categoryAxis = new CategoryAxis
            {
                Position = AxisPosition.Left,
                Title = "Специальность"
            };
            categoryAxis.Labels.AddRange(specialtyCounts.Select(x => x.Specialty));
            SpecialtyModel.Axes.Add(categoryAxis);
            SpecialtyModel.Axes.Add(new LinearAxis
            {
                Position = AxisPosition.Bottom,
                Title = "Количество"
            });

            var barSeries = new BarSeries
            {
                Title = "Выпускники",
                ItemsSource = specialtyCounts,
                ValueField = "Count"
            };
            SpecialtyModel.Series.Add(barSeries);
            plotSpecialty.InvalidatePlot();

            // Динамика не фильтруется
            LoadDynamicsChart();
        }

        private void BtnExport_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new SaveFileDialog
            {
                Filter = "Excel files (*.xlsx)|*.xlsx|Word files (*.docx)|*.docx|PDF files (*.pdf)|*.pdf",
                FileName = "Отчет_трудоустройства"
            };
            if (dialog.ShowDialog() == true)
            {
                string ext = System.IO.Path.GetExtension(dialog.FileName).ToLower();
                try
                {
                    if (ext == ".xlsx")
                        ExportToExcel(dialog.FileName);
                    else if (ext == ".docx")
                        ExportToWord(dialog.FileName);
                    else if (ext == ".pdf")
                        ExportToPdf(dialog.FileName);

                    MessageBox.Show("Отчёт успешно сохранён", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка экспорта: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void ExportToExcel(string filePath)
        {
            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Статистика");
            worksheet.Cell(1, 1).Value = "Статус";
            worksheet.Cell(1, 2).Value = "Количество";
            var statusData = _context.Graduates.GroupBy(g => g.EmploymentStatus.Name)
                .Select(g => new { g.Key, Count = g.Count() }).ToList();
            for (int i = 0; i < statusData.Count; i++)
            {
                worksheet.Cell(i + 2, 1).Value = statusData[i].Key;
                worksheet.Cell(i + 2, 2).Value = statusData[i].Count;
            }
            workbook.SaveAs(filePath);
        }

        private void ExportToWord(string filePath)
        {
            using var document = WordprocessingDocument.Create(filePath, WordprocessingDocumentType.Document);
            var mainPart = document.AddMainDocumentPart();
            mainPart.Document = new WordDocument();
            var body = mainPart.Document.AppendChild(new Body());

            var heading = new Paragraph();
            var headingRun = heading.AppendChild(new Run());
            headingRun.AppendChild(new Text("Статистика трудоустройства"));
            heading.ParagraphProperties = new ParagraphProperties(new Justification() { Val = JustificationValues.Center });
            body.AppendChild(heading);

            var statusData = _context.Graduates.GroupBy(g => g.EmploymentStatus.Name)
                .Select(g => new { g.Key, Count = g.Count() }).ToList();
            var statusPara = new Paragraph();
            statusPara.AppendChild(new Run(new Text("Статусы трудоустройства:")));
            body.AppendChild(statusPara);
            foreach (var item in statusData)
            {
                var p = new Paragraph();
                p.AppendChild(new Run(new Text($"{item.Key}: {item.Count}")));
                body.AppendChild(p);
            }

            mainPart.Document.Save();
        }

        private void ExportToPdf(string filePath)
        {
            QuestPDF.Settings.License = LicenseType.Community;

            var statusData = _context.Graduates.GroupBy(g => g.EmploymentStatus.Name)
                .Select(g => new { g.Key, Count = g.Count() }).ToList();

            var document = PdfDocument.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(21f, 29.7f, Unit.Centimetre);
                    page.Margin(2, Unit.Centimetre);
                    page.Header().Text("Отчёт по трудоустройству").FontSize(20).Bold();
                    page.Content().Column(column =>
                    {
                        column.Item().Text("Статусы трудоустройства:").FontSize(14).Bold();
                        foreach (var item in statusData)
                        {
                            column.Item().Text($"{item.Key}: {item.Count}");
                        }
                    });
                    page.Footer().AlignCenter().Text(text =>
                    {
                        text.Span("Сформировано ");
                        text.CurrentPageNumber();
                    });
                });
            });
            document.GeneratePdf(filePath);
        }
    }
}