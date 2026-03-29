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
    /// Логика взаимодействия для UsersPage.xaml
    /// </summary>
    public partial class UsersPage : Page
    {
        private readonly AppDbContext _context;

        public UsersPage()
        {
            InitializeComponent();
            _context = new AppDbContext();
            LoadUsers();
        }

        private void LoadUsers()
        {
            var query = _context.Users.AsQueryable();
            if (!string.IsNullOrWhiteSpace(txtSearch.Text))
                query = query.Where(u => u.Username.Contains(txtSearch.Text) || u.FullName.Contains(txtSearch.Text));
            dgUsers.ItemsSource = query.ToList();
        }

        private void ApplyFilter(object sender, RoutedEventArgs e) => LoadUsers();
        private void ResetFilter(object sender, RoutedEventArgs e)
        {
            txtSearch.Text = "";
            LoadUsers();
        }

        private void AddUser(object sender, RoutedEventArgs e)
        {
            var window = new UserEditWindow(null, _context);
            if (window.ShowDialog() == true)
            {
                LoadUsers();
                Logger.Log("Добавлен пользователь", "Admin");
            }
        }

        private void EditUser(object sender, RoutedEventArgs e)
        {
            var selected = dgUsers.SelectedItem as User;
            if (selected == null) return;
            var window = new UserEditWindow(selected, _context);
            if (window.ShowDialog() == true)
            {
                LoadUsers();
                Logger.Log($"Отредактирован пользователь {selected.Id}", "Admin");
            }
        }

        private void DeleteUser(object sender, RoutedEventArgs e)
        {
            var selected = dgUsers.SelectedItem as User;
            if (selected == null) return;
            if (selected.Username == "admin")
            {
                MessageBox.Show("Нельзя удалить администратора по умолчанию.", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (MessageBox.Show($"Удалить пользователя {selected.Username}?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                _context.Users.Remove(selected);
                _context.SaveChanges();
                LoadUsers();
                Logger.Log($"Удалён пользователь {selected.Id}", "Admin");
            }
        }
    }
}
