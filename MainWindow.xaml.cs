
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
using EmploymentHelpSystem.Models;
using EmploymentHelpSystem.Views;

namespace EmploymentHelpSystem.Views
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly User _currentUser;

        public MainWindow(User user)
        {
            InitializeComponent();
            _currentUser = user;
            //txtUserInfo.Text = $"{user.FullName} ({user.Role})";

            if (user.Role == "Admin")
                btnUsers.Visibility = Visibility.Visible;

            // Стартовая страница
            ContentFrame.Navigate(new GraduatesPage(_currentUser));
        }

        private void NavigateToGraduates(object sender, RoutedEventArgs e) =>
            ContentFrame.Navigate(new GraduatesPage(_currentUser));

        private void NavigateToVacancies(object sender, RoutedEventArgs e) =>
            ContentFrame.Navigate(new VacanciesPage(_currentUser));

        private void NavigateToEmployers(object sender, RoutedEventArgs e) =>
            ContentFrame.Navigate(new EmployersPage(_currentUser));

        private void NavigateToSpecialties(object sender, RoutedEventArgs e) =>
            ContentFrame.Navigate(new SpecialtiesPage(_currentUser));

        private void NavigateToStatistics(object sender, RoutedEventArgs e) =>
            ContentFrame.Navigate(new StatisticsPage());

        private void NavigateToEvents(object sender, RoutedEventArgs e) =>
            ContentFrame.Navigate(new EventsPage(_currentUser));

        private void NavigateToInfo(object sender, RoutedEventArgs e) =>
            ContentFrame.Navigate(new InfoPage());

        private void NavigateToUsers(object sender, RoutedEventArgs e) =>
            ContentFrame.Navigate(new UsersPage());

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            var login = new LoginWindow();
            login.Show();
            Close();
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void BtnForecast_Click(object sender, RoutedEventArgs e)
        {
            var forecastWindow = new ForecastWindow();
            forecastWindow.Owner = Window.GetWindow(this);
            forecastWindow.ShowDialog();
        }
    }
}