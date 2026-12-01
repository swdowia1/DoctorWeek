using System.Windows.Media;

namespace DoctorPraca.Model
{
    public class RateType
    {
        public int Id { get; set; }

        // Miejsce pracy
        public int WorkplaceId { get; set; }
    public Workplace Workplace { get; set; } = null!;
        // Nazwa rozliczenia, np. Konsultacja, Godzina, Zabieg
        public string Name { get; set; } = string.Empty;

       

        // Stawka za jednostkę grosze
        public int Rate { get; set; }

        public string ColorHex { get; set; } = "#2878D0";

        public SolidColorBrush ColorBrush =>
    new SolidColorBrush(
        (Color)ColorConverter.ConvertFromString(ColorHex));
        public ICollection<WorkEntry> WorkEntries { get; set; }
            = new List<WorkEntry>();
    }
}