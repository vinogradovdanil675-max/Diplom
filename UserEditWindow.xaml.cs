using EmploymentHelpSystem.Data;
using EmploymentHelpSystem.Helpers;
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

namespace EmploymentHelpSystem.Views
{
    /// <summary>
    /// Логика взаимодействия для UserEditWindow.xaml
    /// </summary>
    public partial class UserEditWindow : Window
    {
        private readonly AppDbContext _context;
        private User _user;
        private bool _isEdit;

        public UserEditWindow(User user, AppDbContext context)
        {
            InitializeComponent();
            _context = context;
            _user = user;
            _isEdit = user != null;

            if (_isEdit)
                LoadData();
            else
                _user = new User();
        }

        private void LoadData()
        {
            txtUsername.Text = _user.Username;
            txtFullName.Text = _user.FullName;
            foreach (ComboBoxItem item in cmbRole.Items)
                if (item.Tag.ToString() == _user.Role)
                    cmbRole.SelectedItem = item;
        }

        private void ValidateField(object sender, RoutedEventArgs e)
        {
            if (sender is Control control)
                control.BorderBrush = new SolidColorBrush(Colors.Gray);

            if (sender == txtUsername && string.IsNullOrWhiteSpace(txtUsername.Text))
                SetError(txtUsername, "Логин обязателен");
            else if (sender == txtUsername && !_isEdit && _context.Users.Any(u => u.Username == txtUsername.Text.Trim()))
                SetError(txtUsername, "Пользователь с таким логином уже существует");
        }

        private void SetError(Control control, string message)
        {
            control.BorderBrush = new SolidColorBrush(Colors.Red);
            txtError.Text = message;
        }

        private bool ValidateAll()
        {
            ValidateField(txtUsername, null);

            if (!_isEdit)
            {
                if (string.IsNullOrWhiteSpace(txtPassword.Password))
                    SetError(txtPassword, "Пароль обязателен");
                else if (txtPassword.Password != txtConfirmPassword.Password)
                    SetError(txtConfirmPassword, "Пароли не совпадают");
            }
            else if (!string.IsNullOrWhiteSpace(txtPassword.Password) && txtPassword.Password != txtConfirmPassword.Password)
            {
                SetError(txtConfirmPassword, "Пароли не совпадают");
            }

            return string.IsNullOrEmpty(txtError.Text);
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateAll())
            {
                MessageBox.Show("Исправьте ошибки ввода", "Валидация", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _user.Username = txtUsername.Text.Trim();
            _user.FullName = txtFullName.Text.Trim();
            _user.Role = ((ComboBoxItem)cmbRole.SelectedItem).Tag.ToString();

            if (!_isEdit || !string.IsNullOrWhiteSpace(txtPassword.Password))
            {
                _user.PasswordHash = HashHelper.HashPassword(txtPassword.Password);
            }

            try
            {
                if (!_isEdit)
                    _context.Users.Add(_user);
                else
                    _context.Entry(_user).State = Microsoft.EntityFrameworkCore.EntityState.Modified;

                _context.SaveChanges();
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
