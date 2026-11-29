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

        
        public decimal Quantity { get; set; } = 1;

      
        public int RateSnapshot { get; set; }

        public decimal TotalAmount =>
        Math.Round(Quantity  * RateSnapshot / 100m, 2);

        public string? Notes { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        

      

      
    }
}