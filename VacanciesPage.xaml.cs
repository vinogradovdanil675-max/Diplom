using EmploymentHelpSystem.Data;
using EmploymentHelpSystem.Models;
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
using EmploymentHelpSystem.Services;
using Microsoft.EntityFrameworkCore;

namespace EmploymentHelpSystem.Views
{
    /// <summary>
    /// Логика взаимодействия для VacanciesPage.xaml
    /// </summary>
    public partial class VacanciesPage : Page
    {
        private readonly AppDbContext _context;
        private readonly User _currentUser;

        public VacanciesPage(User currentUser)
        {
            InitializeComponent();
            _context = new AppDbContext();
            _currentUser = currentUser;

            btnAdd.Visibility = (currentUser.Role == "Admin" || currentUser.Role == "Employee") ? Visibility.Visible : Visibility.Collapsed;
            btnEdit.Visibility = (currentUser.Role == "Admin" || currentUser.Role == "Employee") ? Visibility.Visible : Visibility.Collapsed;
            btnDelete.Visibility = (currentUser.Role == "Admin") ? Visibility.Visible : Visibility.Collapsed;

            LoadFilters();
            LoadVacancies();
        }

        private void LoadFilters()
        {
            cmbSpecialty.ItemsSource = _context.Specialties.ToList();
            cmbSpecialty.SelectedIndex = -1;
        }

        private void LoadVacancies()
        {
            var query = _context.Vacancies
                .Include(v => v.Employer)
                .Include(v => v.Specialty)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(txtTitle.Text))
                query = query.Where(v => v.Title.Contains(txtTitle.Text));

            if (cmbSpecialty.SelectedValue != null)
                query = query.Where(v => v.SpecialtyId == (int)cmbSpecialty.SelectedValue);

            if (!string.IsNullOrWhiteSpace(txtSalaryMin.Text) && decimal.TryParse(txtSalaryMin.Text, out decimal min))
                query = query.Where(v => v.SalaryMin >= min);

            if (chkActiveOnly.IsChecked == true)
                query = query.Where(v => v.IsActive);

            dgVacancies.ItemsSource = query.ToList();
        }

        private void ApplyFilters(object sender, RoutedEventArgs e) => LoadVacancies();
        private void ResetFilters(object sender, RoutedEventArgs e)
        {
            txtTitle.Text = "";
            cmbSpecialty.SelectedIndex = -1;
            txtSalaryMin.Text = "";
            chkActiveOnly.IsChecked = true;
            LoadVacancies();
        }

        private void AddVacancy(object sender, RoutedEventArgs e)
        {
            var window = new VacancyEditWindow(null, _context);
            if (window.ShowDialog() == true)
            {
                LoadVacancies();
                Logger.Log("Добавлена новая вакансия", _currentUser.Username);
            }
        }

        private void EditVacancy(object sender, RoutedEventArgs e)
        {
            var selected = dgVacancies.SelectedItem as Vacancy;
            if (selected == null)
            {
                MessageBox.Show("Выберите вакансию", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            var window = new VacancyEditWindow(selected, _context);
            if (window.ShowDialog() == true)
            {
                LoadVacancies();
                Logger.Log($"Отредактирована вакансия {selected.Id}", _currentUser.Username);
            }
        }

        private void DeleteVacancy(object sender, RoutedEventArgs e)
        {
            var selected = dgVacancies.SelectedItem as Vacancy;
            if (selected == null) return;
            if (MessageBox.Show($"Удалить вакансию {selected.Title}?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                _context.Vacancies.Remove(selected);
                _context.SaveChanges();
                LoadVacancies();
                Logger.Log($"Удалена вакансия {selected.Id}", _currentUser.Username);
            }
        }

        private void DgVacancies_SelectionChanged(object sender, SelectionChangedEventArgs e) { }
    }
}
