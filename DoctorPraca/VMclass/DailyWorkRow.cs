namespace DoctorPraca.VMclass
{
    public class DailyWorkRow
    {
        public int Id { get; set; }
        public string WorkType { get; set; } = "";

        public decimal Quantity { get; set; }
        public string QuantityFormatted => $"{Quantity}";

        public decimal HistoricalRate { get; set; }

        public string Description { get; set; } = "";

        public decimal Amount { get; set; }
    }
}
