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
namespace EmploymentHelpSystem.Views
{
    /// <summary>
    /// Логика взаимодействия для SpecialtiesPage.xaml
    /// </summary>
    public partial class SpecialtiesPage : Page
    {
        private readonly AppDbContext _context;
        private readonly User _currentUser;

        public SpecialtiesPage(User currentUser)
        {
            InitializeComponent();
            _context = new AppDbContext();
            _currentUser = currentUser;

            btnAdd.Visibility = (currentUser.Role == "Admin" || currentUser.Role == "Employee") ? Visibility.Visible : Visibility.Collapsed;
            btnEdit.Visibility = (currentUser.Role == "Admin" || currentUser.Role == "Employee") ? Visibility.Visible : Visibility.Collapsed;
            btnDelete.Visibility = (currentUser.Role == "Admin") ? Visibility.Visible : Visibility.Collapsed;

            LoadSpecialties();
        }

        private void LoadSpecialties()
        {
            var query = _context.Specialties.AsQueryable();
            if (!string.IsNullOrWhiteSpace(txtSearch.Text))
                query = query.Where(s => s.Name.Contains(txtSearch.Text) || s.Code.Contains(txtSearch.Text));
            dgSpecialties.ItemsSource = query.ToList();
        }

        private void ApplyFilter(object sender, RoutedEventArgs e) => LoadSpecialties();
        private void ResetFilter(object sender, RoutedEventArgs e)
        {
            txtSearch.Text = "";
            LoadSpecialties();
        }

        private void AddSpecialty(object sender, RoutedEventArgs e)
        {
            var window = new SpecialtyEditWindow(null, _context);
            if (window.ShowDialog() == true)
            {
                LoadSpecialties();
                Logger.Log("Добавлена специальность", _currentUser.Username);
            }
        }

        private void EditSpecialty(object sender, RoutedEventArgs e)
        {
            var selected = dgSpecialties.SelectedItem as Specialty;
            if (selected == null) return;
            var window = new SpecialtyEditWindow(selected, _context);
            if (window.ShowDialog() == true)
            {
                LoadSpecialties();
                Logger.Log($"Отредактирована специальность {selected.Id}", _currentUser.Username);
            }
        }

        private void DeleteSpecialty(object sender, RoutedEventArgs e)
        {
            var selected = dgSpecialties.SelectedItem as Specialty;
            if (selected == null) return;
            if (MessageBox.Show($"Удалить специальность {selected.Name}?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                _context.Specialties.Remove(selected);
                _context.SaveChanges();
                LoadSpecialties();
                Logger.Log($"Удалена специальность {selected.Id}", _currentUser.Username);
            }
        }
    }
}