using EmploymentHelpSystem.Data;
using EmploymentHelpSystem.Views;
using System.Configuration;
using System.Data;
using System.Windows;

namespace EmploymentHelpSystem
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Инициализация БД (если нужно)
            using (var context = new AppDbContext())
            {
                SeedData.Initialize(context);
            }

            // Показываем окно входа
            var login = new LoginWindow();
            login.Show();
        }
    }
}