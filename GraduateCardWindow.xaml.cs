using EmploymentHelpSystem.Data;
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
using Microsoft.EntityFrameworkCore;

namespace EmploymentHelpSystem.Views
{
    /// <summary>
    /// Логика взаимодействия для GraduateCardWindow.xaml
    /// </summary>
    public partial class GraduateCardWindow : Window
    {
        private readonly AppDbContext _context;
        private readonly int _graduateId;

        public GraduateCardWindow(int graduateId, AppDbContext context)
        {
            InitializeComponent();
            _context = context;
            _graduateId = graduateId;
            LoadData();
        }

        private void LoadData()
        {
            var graduate = _context.Graduates
                .Include(g => g.Specialty)
                .Include(g => g.EmploymentStatus)
                .Include(g => g.EmploymentRecords)
                    .ThenInclude(er => er.Employer)
                .FirstOrDefault(g => g.Id == _graduateId);

            if (graduate == null)
            {
                MessageBox.Show("Выпускник не найден", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                Close();
                return;
            }

            txtFullName.Text = $"{graduate.LastName} {graduate.FirstName} {graduate.MiddleName}";
            txtSpecialty.Text = $"Специальность: {graduate.Specialty?.Name}";
            txtBirthDate.Text = $"Дата рождения: {graduate.BirthDate:dd.MM.yyyy}";
            txtPhone.Text = $"Телефон: {graduate.Phone}";
            txtEmail.Text = $"Email: {graduate.Email}";
            txtGraduation.Text = $"Год выпуска: {graduate.GraduationYear}";
            txtScore.Text = $"Средний балл: {graduate.AverageScore:F2}";
            txtStatus.Text = $"Статус: {graduate.EmploymentStatus?.Name}";
            txtResume.Text = graduate.ResumeText ?? "Не указано";

            if (!string.IsNullOrEmpty(graduate.PhotoPath))
            {
                try
                {
                    var bitmap = new BitmapImage(new Uri(graduate.PhotoPath));
                    imgPhoto.Source = bitmap;
                }
                catch { /* не показываем фото при ошибке */ }
            }

            dgEmploymentHistory.ItemsSource = graduate.EmploymentRecords.ToList();
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}