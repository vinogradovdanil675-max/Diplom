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
    /// Логика взаимодействия для VacancyEditWindow.xaml
    /// </summary>
    public partial class VacancyEditWindow : Window
    {
        private readonly AppDbContext _context;
        private Vacancy _vacancy;
        private bool _isEdit;

        public VacancyEditWindow(Vacancy vacancy, AppDbContext context)
        {
            InitializeComponent();
            _context = context;
            _vacancy = vacancy;
            _isEdit = vacancy != null;

            LoadComboBoxes();
            if (_isEdit)
                LoadData();
            else
                _vacancy = new Vacancy { IsActive = true, PublishedDate = DateTime.Now, City = "Миасс" };
        }

        private void LoadComboBoxes()
        {
            cmbEmployer.ItemsSource = _context.Employers.ToList();
            cmbSpecialty.ItemsSource = _context.Specialties.ToList();
        }

        private void LoadData()
        {
            txtTitle.Text = _vacancy.Title;
            cmbEmployer.SelectedValue = _vacancy.EmployerId;
            cmbSpecialty.SelectedValue = _vacancy.SpecialtyId;
            txtSalaryMin.Text = _vacancy.SalaryMin?.ToString();
            txtSalaryMax.Text = _vacancy.SalaryMax?.ToString();
            txtCity.Text = _vacancy.City;
            txtDescription.Text = _vacancy.Description;
            txtRequirements.Text = _vacancy.Requirements;
            chkIsActive.IsChecked = _vacancy.IsActive;
        }

        private void ValidateField(object sender, RoutedEventArgs e)
        {
            if (sender is Control control)
                control.BorderBrush = new SolidColorBrush(Colors.Gray);

            if (sender == txtTitle && string.IsNullOrWhiteSpace(txtTitle.Text))
                SetError(txtTitle, "Название обязательно");
            else if (sender == cmbEmployer && cmbEmployer.SelectedValue == null)
                SetError(cmbEmployer, "Выберите работодателя");
            else if (sender == txtSalaryMin && !string.IsNullOrEmpty(txtSalaryMin.Text) && !decimal.TryParse(txtSalaryMin.Text, out _))
                SetError(txtSalaryMin, "Некорректная сумма");
            else if (sender == txtSalaryMax && !string.IsNullOrEmpty(txtSalaryMax.Text) && !decimal.TryParse(txtSalaryMax.Text, out _))
                SetError(txtSalaryMax, "Некорректная сумма");
        }

        private void SetError(Control control, string message)
        {
            control.BorderBrush = new SolidColorBrush(Colors.Red);
            txtError.Text = message;
        }

        private bool ValidateAll()
        {
            ValidateField(txtTitle, null);
            ValidateField(cmbEmployer, null);
            if (!string.IsNullOrEmpty(txtSalaryMin.Text)) ValidateField(txtSalaryMin, null);
            if (!string.IsNullOrEmpty(txtSalaryMax.Text)) ValidateField(txtSalaryMax, null);
            return string.IsNullOrEmpty(txtError.Text);
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateAll())
            {
                MessageBox.Show("Исправьте ошибки ввода", "Валидация", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _vacancy.Title = txtTitle.Text.Trim();
            _vacancy.EmployerId = (int)cmbEmployer.SelectedValue;
            _vacancy.SpecialtyId = cmbSpecialty.SelectedValue as int?;
            _vacancy.SalaryMin = decimal.TryParse(txtSalaryMin.Text, out var min) ? min : (decimal?)null;
            _vacancy.SalaryMax = decimal.TryParse(txtSalaryMax.Text, out var max) ? max : (decimal?)null;
            _vacancy.City = txtCity.Text.Trim();
            _vacancy.Description = txtDescription.Text;
            _vacancy.Requirements = txtRequirements.Text;
            _vacancy.IsActive = chkIsActive.IsChecked ?? false;
            if (!_isEdit)
                _vacancy.PublishedDate = DateTime.Now;

            try
            {
                if (!_isEdit)
                    _context.Vacancies.Add(_vacancy);
                else
                    _context.Entry(_vacancy).State = Microsoft.EntityFrameworkCore.EntityState.Modified;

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
