using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DoctorPraca.VMclass
{

    public class DailyReportEntry
    {
        public string WorkType { get; set; } = "";

        public string Time { get; set; } = "";

        public decimal HistoricalRate { get; set; }

        public string Description { get; set; } = "";

        public decimal Amount { get; set; }
    }
}
