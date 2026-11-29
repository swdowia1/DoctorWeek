namespace DoctorPraca.VMclass
{
    public class DailyWorkRow
    {
        public int Id { get; set; }
        public string WorkType { get; set; } = "";

        public int Quantity { get; set; }
        public string QuantityFormatted => $"{Quantity / 60:D2}:{Quantity % 60:D2}";

        public decimal HistoricalRate { get; set; }

        public string Description { get; set; } = "";

        public decimal Amount { get; set; }
    }
}
