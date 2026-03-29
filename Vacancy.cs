using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmploymentHelpSystem.Models
{
    public class Vacancy
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public int EmployerId { get; set; }
        public virtual Employer? Employer { get; set; }
        public int? SpecialtyId { get; set; }
        public virtual Specialty? Specialty { get; set; }
        public decimal? SalaryMin { get; set; }
        public decimal? SalaryMax { get; set; }
        public string? Description { get; set; }
        public string? Requirements { get; set; }
        public bool IsActive { get; set; }
        public DateTime PublishedDate { get; set; }
        public string City { get; set; } = "Миасс";
        public virtual ICollection<EmploymentRecord> EmploymentRecords { get; set; } = new List<EmploymentRecord>();
    }
}