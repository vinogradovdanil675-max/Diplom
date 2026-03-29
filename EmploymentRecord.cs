using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmploymentHelpSystem.Models
{
    public class EmploymentRecord
    {
        public int Id { get; set; }
        public int GraduateId { get; set; }
        public virtual Graduate? Graduate { get; set; }
        public int EmployerId { get; set; }
        public virtual Employer? Employer { get; set; }
        public int? VacancyId { get; set; }
        public virtual Vacancy? Vacancy { get; set; }
        public DateTime EmploymentDate { get; set; }
        public string Position { get; set; } = string.Empty;
        public string? Notes { get; set; }
    }
}