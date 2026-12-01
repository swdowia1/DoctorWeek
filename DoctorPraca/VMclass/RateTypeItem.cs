using System.Windows.Media;

namespace DoctorPraca.VMclass
{
    public class RateTypeItem
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public int Rate { get; set; }

        public string RateDisplay { get; set; } = string.Empty;


        public string ColorHex { get; set; } = "#2878D0";

        public SolidColorBrush ColorBrush =>
            new SolidColorBrush(
                (Color)ColorConverter.ConvertFromString(ColorHex)!);



        public string SelectedTimeLabel { get; set; } = "1 h";

        public List<TimeOption> TimeOptions { get; set; } = new();
    }
}
