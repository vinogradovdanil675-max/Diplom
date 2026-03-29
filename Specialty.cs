using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmploymentHelpSystem.Models
{
    public class Specialty
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public virtual ICollection<Graduate> Graduates { get; set; } = new List<Graduate>();
        public virtual ICollection<Vacancy> Vacancies { get; set; } = new List<Vacancy>();
    }
}