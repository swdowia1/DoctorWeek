using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DoctorPraca.VMclass
{

    public class DailyReportEntry
    {
        public int WorkId { get; set; }
        public string WorkType { get; set; } = "";

        public decimal Quantity { get; set; } = 0;

        public decimal HistoricalRate { get; set; }

        public string Description { get; set; } = "";

        public decimal Amount { get; set; }
    }
}
