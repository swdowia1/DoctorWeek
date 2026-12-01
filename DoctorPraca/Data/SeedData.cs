using DoctorPraca.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DoctorPraca.Data
{
    
    public static class SeedData
    {
    
        private static WorkEntry CreateEntry(
            Workplace workplace,
            RateType rateType,
            DateTime date,
            int minutes,
            int rateSnapshot,
            string notes)
        {
            return new WorkEntry
            {
                Workplace = workplace,
                RateType = rateType,
                Date = date,
                Quantity = minutes,
                RateSnapshot = rateSnapshot,
               
                Notes = notes
            };
        }

        public static async Task InitializeAsync(AppDbContext context)
        {
            // Nie dodawaj ponownie danych testowych.
            if (await context.Workplaces.AnyAsync(
                x => x.Name == "Przychodnia Testowa"))
            {
                return;
            }

            var today = DateTime.Today;

            // Początek obecnego miesiąca
            var currentMonth = new DateTime(today.Year, today.Month, 1);

            // Początek poprzedniego i następnego miesiąca
            var previousMonth = currentMonth.AddMonths(-1);
            var nextMonth = currentMonth.AddMonths(1);

            // 1. Przychodnia
            var workplace = new Workplace
            {
                Name = "Przychodnia Testowa",
                Address = "Warszawa",
                Notes = "Dane testowe"
            };

            context.Workplaces.Add(workplace);

            // 2. Cennik
            var konsultacja = new RateType
            {
                Workplace = workplace,
                Name = "Konsultacja",
                Rate = 100
            };

            var zabieg = new RateType
            {
                Workplace = workplace,
                Name = "Zabieg",
                Rate = 200
            };

            var inne = new RateType
            {
                Workplace = workplace,
                Name = "Inne",
                Rate = 0
            };

            context.RateTypes.AddRange(
                konsultacja,
                zabieg,
                inne
            );

            // 3. Wpisy pracy
            var entries = new List<WorkEntry>();

            void AddEntry(
                DateTime date,
                RateType rateType,
                int quantity,
                int rate,
                string notes)
            {
                entries.Add(new WorkEntry
                {
                    Workplace = workplace,
                    RateType = rateType,
                    Date = date,
                    Quantity = quantity,
                    RateSnapshot = rate,
                    Notes = notes
                });
            }

            // POPRZEDNI MIESIĄC
            AddEntry(previousMonth.AddDays(2), konsultacja, 120, 100, "Konsultacje");
            AddEntry(previousMonth.AddDays(5), zabieg, 60, 200, "Zabiegi");
            AddEntry(previousMonth.AddDays(10), konsultacja, 180, 100, "Konsultacje");
            AddEntry(previousMonth.AddDays(15), inne, 1, 15000, "Kamienie");
            AddEntry(previousMonth.AddDays(20), zabieg, 90, 200, "Zabiegi");
            AddEntry(previousMonth.AddDays(25), konsultacja, 120, 100, "Konsultacje");

            // OBECNY MIESIĄC
            AddEntry(currentMonth.AddDays(1), konsultacja, 120, 100, "Konsultacje");
            AddEntry(currentMonth.AddDays(3), zabieg, 60, 200, "Zabiegi");
            AddEntry(currentMonth.AddDays(5), konsultacja, 180, 100, "Konsultacje");
            AddEntry(today, inne, 1, 10000, "Kamienie");
            AddEntry(today.AddDays(1), zabieg, 90, 200, "Zabiegi");
            AddEntry(today.AddDays(5), konsultacja, 120, 100, "Konsultacje");

            // NASTĘPNY MIESIĄC
            AddEntry(nextMonth.AddDays(2), konsultacja, 120, 100, "Konsultacje");
            AddEntry(nextMonth.AddDays(5), zabieg, 60, 200, "Zabiegi");
            AddEntry(nextMonth.AddDays(10), konsultacja, 180, 100, "Konsultacje");
            AddEntry(nextMonth.AddDays(15), inne, 1, 20000, "Kamienie");
            AddEntry(nextMonth.AddDays(20), zabieg, 90, 200, "Zabiegi");
            AddEntry(nextMonth.AddDays(25), konsultacja, 120, 100, "Konsultacje");

            context.WorkEntries.AddRange(entries);

            await context.SaveChangesAsync();
        }

    }
}
