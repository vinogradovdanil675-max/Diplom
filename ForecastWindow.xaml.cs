using EmploymentHelpSystem.Data;
using EmploymentHelpSystem.Services;
using OxyPlot.Axes;
using OxyPlot.Series;
using OxyPlot;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace EmploymentHelpSystem.Views
{
    /// <summary>
    /// Логика взаимодействия для ForecastWindow.xaml
    /// </summary>
    public partial class ForecastWindow : Window
    {
        private readonly AppDbContext _context;
        private readonly ForecastService _forecastService;

        public ForecastWindow()
        {
            InitializeComponent();
            _context = new AppDbContext();
            _forecastService = new ForecastService(_context);
            LoadForecast();
        }

        private void LoadForecast()
        {
            var forecastData = _forecastService.GetDemandForecast();

            // Отображаем в таблице
            dgForecast.ItemsSource = forecastData;

            // Строим график: спрос (вакансии) и предложение (выпускники)
            var model = new PlotModel { Title = "Сравнение спроса и предложения по специальностям" };
            var categoryAxis = new CategoryAxis { Position = AxisPosition.Left, Title = "Специальность" };
            categoryAxis.Labels.AddRange(forecastData.Select(f => f.SpecialtyName));

            var valueAxis = new LinearAxis { Position = AxisPosition.Bottom, Title = "Количество" };

            model.Axes.Add(categoryAxis);
            model.Axes.Add(valueAxis);

            var supplySeries = new BarSeries
            {
                Title = "Выпускники",
                ItemsSource = forecastData,
                ValueField = "GraduatesCount",
                FillColor = OxyColors.SteelBlue
            };
            var demandSeries = new BarSeries
            {
                Title = "Вакансии (текущие)",
                ItemsSource = forecastData,
                ValueField = "VacancyCount",
                FillColor = OxyColors.Orange
            };

            model.Series.Add(supplySeries);
            model.Series.Add(demandSeries);

            plotDemandSupply.Model = model;
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e) => Close();
    }
}