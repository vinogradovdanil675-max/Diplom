using EmploymentHelpSystem.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmploymentHelpSystem.Services
{
    public class ForecastService
    {
        private readonly AppDbContext _context;

        public ForecastService(AppDbContext context)
        {
            _context = context;
        }

        public class SpecialtyDemand
        {
            public string SpecialtyName { get; set; }
            public int GraduatesCount { get; set; }      // выпускники за последние 2 года
            public int VacancyCount { get; set; }        // текущие активные вакансии
            public int ForecastNextYear { get; set; }    // прогноз количества вакансий на след. год
            public double TrendSlope { get; set; }       // наклон тренда (рост/спад)
        }

        public List<SpecialtyDemand> GetDemandForecast()
        {
            var specialties = _context.Specialties.ToList();
            var currentYear = DateTime.Now.Year;
            var lastTwoYears = new[] { currentYear - 1, currentYear };

            var result = new List<SpecialtyDemand>();

            foreach (var specialty in specialties)
            {
                // Выпускники за последние 2 года (предполагаем, что они уже ищут работу)
                var graduatesCount = _context.Graduates
                    .Count(g => g.SpecialtyId == specialty.Id && lastTwoYears.Contains(g.GraduationYear));

                // Активные вакансии (текущие)
                var vacancyCount = _context.Vacancies
                    .Count(v => v.SpecialtyId == specialty.Id && v.IsActive);

                // Исторические данные о вакансиях по годам (например, за последние 5 лет)
                var historical = _context.Vacancies
                    .Where(v => v.SpecialtyId == specialty.Id && v.PublishedDate.Year >= currentYear - 4)
                    .GroupBy(v => v.PublishedDate.Year)
                    .Select(g => new { Year = g.Key, Count = g.Count() })
                    .OrderBy(x => x.Year)
                    .ToList();

                int forecast = vacancyCount; // по умолчанию текущее значение
                double slope = 0;

                if (historical.Count >= 2)
                {
                    // Линейная регрессия: y = a + b*x, x – год, y – количество вакансий
                    double sumX = historical.Sum(h => (double)h.Year);
                    double sumY = historical.Sum(h => (double)h.Count);
                    double sumXY = historical.Sum(h => (double)h.Year * h.Count);
                    double sumX2 = historical.Sum(h => (double)h.Year * h.Year);
                    int n = historical.Count;

                    double b = (n * sumXY - sumX * sumY) / (n * sumX2 - sumX * sumX);
                    double a = (sumY - b * sumX) / n;
                    slope = b;

                    // Прогноз на следующий год
                    int nextYear = currentYear + 1;
                    double predicted = a + b * nextYear;
                    forecast = (int)Math.Max(0, Math.Round(predicted));
                }

                result.Add(new SpecialtyDemand
                {
                    SpecialtyName = specialty.Name,
                    GraduatesCount = graduatesCount,
                    VacancyCount = vacancyCount,
                    ForecastNextYear = forecast,
                    TrendSlope = slope
                });
            }

            return result.OrderByDescending(r => r.ForecastNextYear).ToList();
        }
    }
}