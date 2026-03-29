using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmploymentHelpSystem.Models
{
    public class Graduate
    {
        public int Id { get; set; }
        public string LastName { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string? MiddleName { get; set; }
        public DateTime BirthDate { get; set; }
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int SpecialtyId { get; set; }
        public virtual Specialty? Specialty { get; set; }
        public int GraduationYear { get; set; }
        public double AverageScore { get; set; }
        public string? PhotoPath { get; set; }
        public string? ResumeText { get; set; }
        public int EmploymentStatusId { get; set; }
        public virtual EmploymentStatus? EmploymentStatus { get; set; }
        public virtual ICollection<EmploymentRecord> EmploymentRecords { get; set; } = new List<EmploymentRecord>();
    }
}