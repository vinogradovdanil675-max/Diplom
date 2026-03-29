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
    /// Логика взаимодействия для GraduatesPage.xaml
    /// </summary>
    public partial class GraduatesPage : Page
    {
        private readonly AppDbContext _context;
        private readonly User _currentUser;

        public GraduatesPage(User currentUser)
        {
            InitializeComponent();
            _context = new AppDbContext();
            _currentUser = currentUser;

            // Настройка видимости кнопок по роли
            btnAdd.Visibility = (currentUser.Role == "Admin" || currentUser.Role == "Employee") ? Visibility.Visible : Visibility.Collapsed;
            btnEdit.Visibility = (currentUser.Role == "Admin" || currentUser.Role == "Employee") ? Visibility.Visible : Visibility.Collapsed;
            btnDelete.Visibility = (currentUser.Role == "Admin") ? Visibility.Visible : Visibility.Collapsed;

            LoadFilters();
            LoadGraduates();
        }

        private void LoadFilters()
        {
            cmbSpecialty.ItemsSource = _context.Specialties.ToList();
            cmbSpecialty.SelectedIndex = -1;

            cmbStatus.ItemsSource = _context.EmploymentStatuses.ToList();
            cmbStatus.SelectedIndex = -1;

            var years = _context.Graduates.Select(g => g.GraduationYear).Distinct().OrderBy(y => y).ToList();
            cmbGraduationYear.ItemsSource = years;
            cmbGraduationYear.SelectedIndex = -1;
        }

        private void LoadGraduates()
        {
            var query = _context.Graduates
                .Include(g => g.Specialty)
                .Include(g => g.EmploymentStatus)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(txtSearch.Text))
                query = query.Where(g => (g.LastName + " " + g.FirstName + " " + g.MiddleName).Contains(txtSearch.Text));

            if (cmbSpecialty.SelectedValue != null)
                query = query.Where(g => g.SpecialtyId == (int)cmbSpecialty.SelectedValue);

            if (cmbGraduationYear.SelectedItem != null)
                query = query.Where(g => g.GraduationYear == (int)cmbGraduationYear.SelectedItem);

            if (cmbStatus.SelectedValue != null)
                query = query.Where(g => g.EmploymentStatusId == (int)cmbStatus.SelectedValue);

            dgGraduates.ItemsSource = query.ToList();
        }

        private void ApplyFilters(object sender, RoutedEventArgs e) => LoadGraduates();
        private void ResetFilters(object sender, RoutedEventArgs e)
        {
            txtSearch.Text = "";
            cmbSpecialty.SelectedIndex = -1;
            cmbGraduationYear.SelectedIndex = -1;
            cmbStatus.SelectedIndex = -1;
            LoadGraduates();
        }

        private void AddGraduate(object sender, RoutedEventArgs e)
        {
            var window = new GraduateEditWindow(null, _context);
            if (window.ShowDialog() == true)
            {
                LoadGraduates();
                Logger.Log("Добавлен новый выпускник", _currentUser.Username);
            }
        }

        private void EditGraduate(object sender, RoutedEventArgs e)
        {
            var selected = dgGraduates.SelectedItem as Graduate;
            if (selected == null)
            {
                MessageBox.Show("Выберите выпускника для редактирования", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            var window = new GraduateEditWindow(selected, _context);
            if (window.ShowDialog() == true)
            {
                LoadGraduates();
                Logger.Log($"Отредактирован выпускник {selected.Id}", _currentUser.Username);
            }
        }

        private void DeleteGraduate(object sender, RoutedEventArgs e)
        {
            var selected = dgGraduates.SelectedItem as Graduate;
            if (selected == null)
            {
                MessageBox.Show("Выберите выпускника для удаления", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            if (MessageBox.Show($"Удалить выпускника {selected.LastName} {selected.FirstName}?",
                "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                _context.Graduates.Remove(selected);
                _context.SaveChanges();
                LoadGraduates();
                Logger.Log($"Удалён выпускник {selected.Id}", _currentUser.Username);
            }
        }

        private void ViewGraduateCard(object sender, RoutedEventArgs e)
        {
            var selected = dgGraduates.SelectedItem as Graduate;
            if (selected == null)
            {
                MessageBox.Show("Выберите выпускника", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            var cardWindow = new GraduateCardWindow(selected.Id, _context);
            cardWindow.ShowDialog();
        }

        private void GenerateResume(object sender, RoutedEventArgs e)
        {
            var selected = dgGraduates.SelectedItem as Graduate;
            if (selected == null)
            {
                MessageBox.Show("Выберите выпускника", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            // TODO: реализовать генерацию резюме
            MessageBox.Show("Функция генерации резюме будет реализована позже.", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void DgGraduates_SelectionChanged(object sender, SelectionChangedEventArgs e) { }
    }
}
