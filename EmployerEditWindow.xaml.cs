using EmploymentHelpSystem.Data;
using EmploymentHelpSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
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
    /// Логика взаимодействия для EmployerEditWindow.xaml
    /// </summary>
    public partial class EmployerEditWindow : Window
    {
        private readonly AppDbContext _context;
        private Employer _employer;
        private bool _isEdit;

        public EmployerEditWindow(Employer employer, AppDbContext context)
        {
            InitializeComponent();
            _context = context;
            _employer = employer;
            _isEdit = employer != null;

            if (_isEdit)
                LoadData();
            else
                _employer = new Employer();
        }

        private void LoadData()
        {
            txtCompanyName.Text = _employer.CompanyName;
            txtContactPerson.Text = _employer.ContactPerson;
            txtPhone.Text = _employer.Phone;
            txtEmail.Text = _employer.Email;
            txtWebsite.Text = _employer.Website;
            txtAddress.Text = _employer.Address;
            txtDescription.Text = _employer.Description;
        }

        private void ValidateField(object sender, RoutedEventArgs e)
        {
            if (sender is Control control)
                control.BorderBrush = new SolidColorBrush(Colors.Gray);

            if (sender == txtCompanyName && string.IsNullOrWhiteSpace(txtCompanyName.Text))
                SetError(txtCompanyName, "Название компании обязательно");
            else if (sender == txtPhone && !string.IsNullOrWhiteSpace(txtPhone.Text) && !Regex.IsMatch(txtPhone.Text, @"^\+?[\d\s\-\(\)]{10,15}$"))
                SetError(txtPhone, "Некорректный телефон");
            else if (sender == txtEmail && !string.IsNullOrWhiteSpace(txtEmail.Text) && !Regex.IsMatch(txtEmail.Text, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                SetError(txtEmail, "Некорректный email");
        }

        private void SetError(Control control, string message)
        {
            control.BorderBrush = new SolidColorBrush(Colors.Red);
            txtError.Text = message;
        }

        private bool ValidateAll()
        {
            ValidateField(txtCompanyName, null);
            if (!string.IsNullOrWhiteSpace(txtPhone.Text)) ValidateField(txtPhone, null);
            if (!string.IsNullOrWhiteSpace(txtEmail.Text)) ValidateField(txtEmail, null);
            return string.IsNullOrEmpty(txtError.Text);
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateAll())
            {
                MessageBox.Show("Исправьте ошибки ввода", "Валидация", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _employer.CompanyName = txtCompanyName.Text.Trim();
            _employer.ContactPerson = txtContactPerson.Text.Trim();
            _employer.Phone = txtPhone.Text.Trim();
            _employer.Email = txtEmail.Text.Trim();
            _employer.Website = txtWebsite.Text.Trim();
            _employer.Address = txtAddress.Text.Trim();
            _employer.Description = txtDescription.Text;

            try
            {
                if (!_isEdit)
                    _context.Employers.Add(_employer);
                else
                    _context.Entry(_employer).State = Microsoft.EntityFrameworkCore.EntityState.Modified;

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

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}