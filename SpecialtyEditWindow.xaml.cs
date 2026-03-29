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

namespace EmploymentHelpSystem.Views
{
    /// <summary>
    /// Логика взаимодействия для SpecialtyEditWindow.xaml
    /// </summary>
    public partial class SpecialtyEditWindow : Window
    {
        private readonly AppDbContext _context;
        private Specialty _specialty;
        private bool _isEdit;

        public SpecialtyEditWindow(Specialty specialty, AppDbContext context)
        {
            InitializeComponent();
            _context = context;
            _specialty = specialty;
            _isEdit = specialty != null;

            if (_isEdit)
                LoadData();
            else
                _specialty = new Specialty();
        }

        private void LoadData()
        {
            txtCode.Text = _specialty.Code;
            txtName.Text = _specialty.Name;
            txtDepartment.Text = _specialty.Department;
        }

        private void ValidateField(object sender, RoutedEventArgs e)
        {
            if (sender is Control control)
                control.BorderBrush = new SolidColorBrush(Colors.Gray);

            if (sender == txtCode && string.IsNullOrWhiteSpace(txtCode.Text))
                SetError(txtCode, "Код обязателен");
            else if (sender == txtName && string.IsNullOrWhiteSpace(txtName.Text))
                SetError(txtName, "Название обязательно");
        }

        private void SetError(Control control, string message)
        {
            control.BorderBrush = new SolidColorBrush(Colors.Red);
            txtError.Text = message;
        }

        private bool ValidateAll()
        {
            ValidateField(txtCode, null);
            ValidateField(txtName, null);
            return string.IsNullOrEmpty(txtError.Text);
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateAll())
            {
                MessageBox.Show("Исправьте ошибки ввода", "Валидация", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _specialty.Code = txtCode.Text.Trim();
            _specialty.Name = txtName.Text.Trim();
            _specialty.Department = txtDepartment.Text.Trim();

            try
            {
                if (!_isEdit)
                    _context.Specialties.Add(_specialty);
                else
                    _context.Entry(_specialty).State = Microsoft.EntityFrameworkCore.EntityState.Modified;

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