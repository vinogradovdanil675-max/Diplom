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
    /// Логика взаимодействия для EmployersPage.xaml
    /// </summary>
    public partial class EmployersPage : Page
    {
        private readonly AppDbContext _context;
        private readonly User _currentUser;

        public EmployersPage(User currentUser)
        {
            InitializeComponent();
            _context = new AppDbContext();
            _currentUser = currentUser;

            btnAdd.Visibility = (currentUser.Role == "Admin" || currentUser.Role == "Employee") ? Visibility.Visible : Visibility.Collapsed;
            btnEdit.Visibility = (currentUser.Role == "Admin" || currentUser.Role == "Employee") ? Visibility.Visible : Visibility.Collapsed;
            btnDelete.Visibility = (currentUser.Role == "Admin") ? Visibility.Visible : Visibility.Collapsed;

            LoadEmployers();
        }

        private void LoadEmployers()
        {
            var query = _context.Employers.AsQueryable();
            if (!string.IsNullOrWhiteSpace(txtSearch.Text))
                query = query.Where(e => e.CompanyName.Contains(txtSearch.Text) || e.ContactPerson.Contains(txtSearch.Text));
            dgEmployers.ItemsSource = query.ToList();
        }

        private void ApplyFilter(object sender, RoutedEventArgs e) => LoadEmployers();
        private void ResetFilter(object sender, RoutedEventArgs e)
        {
            txtSearch.Text = "";
            LoadEmployers();
        }

        private void AddEmployer(object sender, RoutedEventArgs e)
        {
            var window = new EmployerEditWindow(null, _context);
            if (window.ShowDialog() == true)
            {
                LoadEmployers();
                Logger.Log("Добавлен работодатель", _currentUser.Username);
            }
        }

        private void EditEmployer(object sender, RoutedEventArgs e)
        {
            var selected = dgEmployers.SelectedItem as Employer;
            if (selected == null) return;
            var window = new EmployerEditWindow(selected, _context);
            if (window.ShowDialog() == true)
            {
                LoadEmployers();
                Logger.Log($"Отредактирован работодатель {selected.Id}", _currentUser.Username);
            }
        }

        private void DeleteEmployer(object sender, RoutedEventArgs e)
        {
            var selected = dgEmployers.SelectedItem as Employer;
            if (selected == null) return;
            if (MessageBox.Show($"Удалить {selected.CompanyName}?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                _context.Employers.Remove(selected);
                _context.SaveChanges();
                LoadEmployers();
                Logger.Log($"Удалён работодатель {selected.Id}", _currentUser.Username);
            }
        }
    }
}
