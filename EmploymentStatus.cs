using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmploymentHelpSystem.Models
{
    public class EmploymentStatus
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public virtual ICollection<Graduate> Graduates { get; set; } = new List<Graduate>();
    }
}