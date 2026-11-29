namespace DoctorPraca.VMclass
{
    public class RateTypeItem
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public int Rate { get; set; }

        public string RateDisplay { get; set; } = string.Empty;






        public string SelectedTimeLabel { get; set; } = "1 h";

        public List<TimeOption> TimeOptions { get; set; } = new();
    }
}
