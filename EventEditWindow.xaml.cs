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
    /// Логика взаимодействия для EventEditWindow.xaml
    /// </summary>
    public partial class EventEditWindow : Window
    {
        private readonly AppDbContext _context;
        private Consultation _event;
        private bool _isEdit;

        public EventEditWindow(Consultation ev, AppDbContext context)
        {
            InitializeComponent();
            _context = context;
            _event = ev;
            _isEdit = ev != null;

            if (_isEdit)
                LoadData();
            else
                _event = new Consultation { EventDate = DateTime.Now };
        }

        private void LoadData()
        {
            txtTitle.Text = _event.Title;
            foreach (ComboBoxItem item in cmbEventType.Items)
                if (item.Tag.ToString() == _event.EventType)
                    cmbEventType.SelectedItem = item;
            dpDate.SelectedDate = _event.EventDate;
            txtLocation.Text = _event.Location;
            txtDescription.Text = _event.Description;
        }

        private void ValidateField(object sender, RoutedEventArgs e)
        {
            if (sender is Control control)
                control.BorderBrush = new SolidColorBrush(Colors.Gray);

            if (sender == txtTitle && string.IsNullOrWhiteSpace(txtTitle.Text))
                SetError(txtTitle, "Название обязательно");
            else if (sender == cmbEventType && cmbEventType.SelectedItem == null)
                SetError(cmbEventType, "Выберите тип");
            else if (sender == dpDate && dpDate.SelectedDate == null)
                SetError(dpDate, "Выберите дату");
        }

        private void SetError(Control control, string message)
        {
            control.BorderBrush = new SolidColorBrush(Colors.Red);
            txtError.Text = message;
        }

        private bool ValidateAll()
        {
            ValidateField(txtTitle, null);
            ValidateField(cmbEventType, null);
            ValidateField(dpDate, null);
            return string.IsNullOrEmpty(txtError.Text);
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateAll())
            {
                MessageBox.Show("Исправьте ошибки ввода", "Валидация", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _event.Title = txtTitle.Text.Trim();
            _event.EventType = ((ComboBoxItem)cmbEventType.SelectedItem).Tag.ToString();
            _event.EventDate = dpDate.SelectedDate.Value;
            _event.Location = txtLocation.Text.Trim();
            _event.Description = txtDescription.Text;

            try
            {
                if (!_isEdit)
                    _context.Consultations.Add(_event);
                else
                    _context.Entry(_event).State = Microsoft.EntityFrameworkCore.EntityState.Modified;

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