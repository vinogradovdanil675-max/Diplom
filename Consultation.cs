using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmploymentHelpSystem.Models
{
    public class Consultation
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime EventDate { get; set; }
        public string EventType { get; set; } = string.Empty; // "Ярмарка вакансий", "Консультация", "Тренинг", "Мастер-класс"
        public string? Location { get; set; }
    }
}
