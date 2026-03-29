using EmploymentHelpSystem.Data;
using EmploymentHelpSystem.Models;
using Microsoft.Win32;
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
    /// Логика взаимодействия для GraduateEditWindow.xaml
    /// </summary>
    public partial class GraduateEditWindow : Window
    {
        private readonly AppDbContext _context;
        private Graduate _graduate;
        private bool _isEdit;

        public GraduateEditWindow(Graduate graduate, AppDbContext context)
        {
            InitializeComponent();
            _context = context;
            _graduate = graduate;
            _isEdit = graduate != null;

            LoadComboBoxes();
            if (_isEdit)
                LoadData();
            else
                _graduate = new Graduate();
        }

        private void LoadComboBoxes()
        {
            cmbSpecialty.ItemsSource = _context.Specialties.ToList();
            cmbStatus.ItemsSource = _context.EmploymentStatuses.ToList();

            // Годы выпуска: текущий и предыдущие 10 лет
            int currentYear = DateTime.Now.Year;
            for (int y = currentYear - 5; y <= currentYear; y++)
                cmbGraduationYear.Items.Add(y);
            cmbGraduationYear.SelectedItem = currentYear;
        }

        private void LoadData()
        {
            txtLastName.Text = _graduate.LastName;
            txtFirstName.Text = _graduate.FirstName;
            txtMiddleName.Text = _graduate.MiddleName;
            dpBirthDate.SelectedDate = _graduate.BirthDate;
            txtPhone.Text = _graduate.Phone;
            txtEmail.Text = _graduate.Email;
            cmbSpecialty.SelectedValue = _graduate.SpecialtyId;
            cmbGraduationYear.SelectedItem = _graduate.GraduationYear;
            txtAverageScore.Text = _graduate.AverageScore.ToString();
            cmbStatus.SelectedValue = _graduate.EmploymentStatusId;
            txtPhotoPath.Text = _graduate.PhotoPath;
            txtResume.Text = _graduate.ResumeText;
        }

        private void ValidateField(object sender, RoutedEventArgs e)
        {
            // Сброс стиля
            if (sender is Control control)
                control.BorderBrush = new SolidColorBrush(Colors.Gray);

            // Проверка конкретных полей
            if (sender == txtLastName && string.IsNullOrWhiteSpace(txtLastName.Text))
                SetError(txtLastName, "Фамилия обязательна");
            else if (sender == txtFirstName && string.IsNullOrWhiteSpace(txtFirstName.Text))
                SetError(txtFirstName, "Имя обязательно");
            else if (sender == txtPhone && !Regex.IsMatch(txtPhone.Text, @"^\+?[\d\s\-\(\)]{10,15}$"))
                SetError(txtPhone, "Введите корректный номер телефона");
            else if (sender == txtEmail && !Regex.IsMatch(txtEmail.Text, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                SetError(txtEmail, "Введите корректный email");
            else if (sender == cmbSpecialty && cmbSpecialty.SelectedValue == null)
                SetError(cmbSpecialty, "Выберите специальность");
            else if (sender == cmbGraduationYear && !int.TryParse(cmbGraduationYear.Text, out _))
                SetError(cmbGraduationYear, "Введите год выпуска");
            else if (sender == txtAverageScore)
            {
                if (!double.TryParse(txtAverageScore.Text, out double score) || score < 2 || score > 5)
                    SetError(txtAverageScore, "Средний балл от 2 до 5");
            }
            else if (sender == cmbStatus && cmbStatus.SelectedValue == null)
                SetError(cmbStatus, "Выберите статус");
        }

        private void SetError(Control control, string message)
        {
            control.BorderBrush = new SolidColorBrush(Colors.Red);
            txtError.Text = message;
        }

        private void SelectPhoto_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog
            {
                Filter = "Изображения|*.jpg;*.jpeg;*.png;*.bmp",
                Title = "Выберите фото"
            };
            if (dialog.ShowDialog() == true)
            {
                txtPhotoPath.Text = dialog.FileName;
            }
        }

        private bool ValidateAll()
        {
            // Принудительно проверим все поля
            ValidateField(txtLastName, null);
            ValidateField(txtFirstName, null);
            ValidateField(txtPhone, null);
            ValidateField(txtEmail, null);
            ValidateField(cmbSpecialty, null);
            ValidateField(cmbGraduationYear, null);
            ValidateField(txtAverageScore, null);
            ValidateField(cmbStatus, null);

            return string.IsNullOrEmpty(txtError.Text);
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateAll())
            {
                MessageBox.Show("Исправьте ошибки ввода", "Валидация", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Заполнение объекта
            _graduate.LastName = txtLastName.Text.Trim();
            _graduate.FirstName = txtFirstName.Text.Trim();
            _graduate.MiddleName = txtMiddleName.Text.Trim();
            _graduate.BirthDate = dpBirthDate.SelectedDate ?? DateTime.Now;
            _graduate.Phone = txtPhone.Text.Trim();
            _graduate.Email = txtEmail.Text.Trim();
            _graduate.SpecialtyId = (int)cmbSpecialty.SelectedValue;
            _graduate.GraduationYear = int.Parse(cmbGraduationYear.Text);
            _graduate.AverageScore = double.Parse(txtAverageScore.Text);
            _graduate.EmploymentStatusId = (int)cmbStatus.SelectedValue;
            _graduate.PhotoPath = txtPhotoPath.Text;
            _graduate.ResumeText = txtResume.Text;

            try
            {
                if (!_isEdit)
                    _context.Graduates.Add(_graduate);
                else
                    _context.Entry(_graduate).State = Microsoft.EntityFrameworkCore.EntityState.Modified;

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