using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DoctorPraca.Model
{
    public class WorkSchedule
    {
        public int Id { get; set; }

        public int WorkplaceId { get; set; }
        public Workplace Workplace { get; set; } = null!;

        // 1 = poniedziałek, 7 = niedziela
        public int DayOfWeek { get; set; }

        public int RateTypeId { get; set; }
        public RateType RateType { get; set; } = null!;

        // Czas pracy w minutach
        public int Quantity { get; set; }
    }
}
