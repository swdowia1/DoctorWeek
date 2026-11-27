namespace DoctorPraca.Model
{
    public class WorkEntry
    {
        public int Id { get; set; }

        public int WorkplaceId { get; set; }
public Workplace Workplace { get; set; } = null!;
        public int RateTypeId { get; set; }
  public RateType RateType { get; set; } = null!;
        public DateTime Date { get; set; }

        // Ilość godzin, wizyt lub sztuk.
        // Dla Fixed i OneTime przyjmujemy 1.
        public int Quantity { get; set; } = 1;

        // Stawka zapisana w momencie wykonania pracy.
        public int RateSnapshot { get; set; }

        // Końcowa kwota za wpis.
        public decimal TotalAmount { get; set; }

        public string? Notes { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        

      

      
    }
}