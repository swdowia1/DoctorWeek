using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DoctorPraca.Model
{
    public class WorkSchedule
    {
        public Guid Id { get; set; } = Guid.NewGuid();


        // 1 = poniedziałek, 7 = niedziela
        public int DayOfWeek { get; set; }

        public int RateTypeId { get; set; }
        public RateType RateType { get; set; } = null!;

      
        public decimal Quantity { get; set; }
    }
}
