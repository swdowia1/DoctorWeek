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

        // Czy pozycja jest aktywna
        public bool IsActive { get; set; } = true;

        // Nawigacja EF Core
    

        public ICollection<WorkEntry> WorkEntries { get; set; }
            = new List<WorkEntry>();
    }
}