using System.Globalization;

namespace DoctorPraca.VMclass
{
    public class DailyReportGroup
    {
        public DateTime Date { get; set; }
        public string DateDisplay =>
    Date.ToString("d MMMM, dddd",
        new CultureInfo("pl-PL"));
        public decimal TotalAmount { get; set; }

        public List<DailyReportEntry> Entries { get; set; } = new();
    }
}
