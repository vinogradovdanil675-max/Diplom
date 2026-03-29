using EmploymentHelpSystem.Data;
using EmploymentHelpSystem.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
    /// Логика взаимодействия для EventsPage.xaml
    /// </summary>
    public partial class EventsPage : Page
    {
        private readonly AppDbContext _context;
        private readonly User _currentUser;

        public EventsPage(User currentUser)
        {
            InitializeComponent();
            _context = new AppDbContext();
            _currentUser = currentUser;

            btnAdd.Visibility = (currentUser.Role == "Admin" || currentUser.Role == "Employee") ? Visibility.Visible : Visibility.Collapsed;
            btnEdit.Visibility = (currentUser.Role == "Admin" || currentUser.Role == "Employee") ? Visibility.Visible : Visibility.Collapsed;
            btnDelete.Visibility = (currentUser.Role == "Admin") ? Visibility.Visible : Visibility.Collapsed;

            LoadFilters();
            LoadEvents();
        }

        private void LoadFilters()
        {
            var types = new ObservableCollection<string> { "Ярмарка вакансий", "Консультация", "Тренинг", "Мастер-класс" };
            cmbType.ItemsSource = types;
            cmbType.SelectedIndex = -1;
        }

        private void LoadEvents()
        {
            var query = _context.Consultations.AsQueryable();

            if (!string.IsNullOrWhiteSpace(txtTitle.Text))
                query = query.Where(e => e.Title.Contains(txtTitle.Text));

            if (cmbType.SelectedItem != null)
                query = query.Where(e => e.EventType == cmbType.SelectedItem.ToString());

            if (dpDate.SelectedDate.HasValue)
                query = query.Where(e => e.EventDate.Date == dpDate.SelectedDate.Value.Date);

            dgEvents.ItemsSource = query.OrderBy(e => e.EventDate).ToList();
        }

        private void ApplyFilters(object sender, RoutedEventArgs e) => LoadEvents();
        private void ResetFilters(object sender, RoutedEventArgs e)
        {
            txtTitle.Text = "";
            cmbType.SelectedIndex = -1;
            dpDate.SelectedDate = null;
            LoadEvents();
        }

        private void AddEvent(object sender, RoutedEventArgs e)
        {
            var window = new EventEditWindow(null, _context);
            if (window.ShowDialog() == true)
            {
                LoadEvents();
                Logger.Log("Добавлено мероприятие", _currentUser.Username);
            }
        }

        private void EditEvent(object sender, RoutedEventArgs e)
        {
            var selected = dgEvents.SelectedItem as Consultation;
            if (selected == null) return;
            var window = new EventEditWindow(selected, _context);
            if (window.ShowDialog() == true)
            {
                LoadEvents();
                Logger.Log($"Отредактировано мероприятие {selected.Id}", _currentUser.Username);
            }
        }

        private void DeleteEvent(object sender, RoutedEventArgs e)
        {
            var selected = dgEvents.SelectedItem as Consultation;
            if (selected == null) return;
            if (MessageBox.Show($"Удалить мероприятие {selected.Title}?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                _context.Consultations.Remove(selected);
                _context.SaveChanges();
                LoadEvents();
                Logger.Log($"Удалено мероприятие {selected.Id}", _currentUser.Username);
            }
        }
    }
}