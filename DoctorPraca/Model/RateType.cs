namespace DoctorPraca.Model
{
    public class RateType
    {
        public int Id { get; set; }

        // Miejsce pracy
        public int WorkplaceId { get; set; }

        // Nazwa rozliczenia, np. Konsultacja, Godzina, Zabieg
        public string Name { get; set; } = string.Empty;

       

        // Stawka za jednostkę
        public decimal Rate { get; set; }

        // Czy pozycja jest aktywna
        public bool IsActive { get; set; } = true;

        // Nawigacja EF Core
        public Workplace Workplace { get; set; } = null!;

        public ICollection<WorkEntry> WorkEntries { get; set; }
            = new List<WorkEntry>();
    }
}