using DoctorPraca.VMclass;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DoctorPraca.Model
{
    public class Workplace
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public string? Address { get; set; }

        public string? Notes { get; set; }

        [NotMapped]
        public WorkplaceActivity Activity { get; set; } = new();
        public ICollection<RateType> RateTypes { get; set; }
            = new List<RateType>();

        public ICollection<WorkEntry> WorkEntries { get; set; }
            = new List<WorkEntry>();
    }
}
