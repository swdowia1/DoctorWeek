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
        public static async Task InitializeAsync(AppDbContext context)
        {
            // Nie dodawaj ponownie danych testowych.
            if (await context.Workplaces.AnyAsync(
                x => x.Name == "Przychodnia Testowa"))
            {
                return;
            }

            // 1. Przychodnia
            var workplace = new Workplace
            {
                Name = "Przychodnia Testowa",
                Address = "Warszawa",
                Notes = "Dane testowe",
                IsActive = true
            };

            context.Workplaces.Add(workplace);

            // 2. Cennik
            var Konsultacja = new RateType
            {
                Workplace = workplace,
                Name = "Konsultacja",
                Rate = 10000,
                IsActive = true
            };

            var Zabieg = new RateType
            {
                Workplace = workplace,
                Name = "Zabieg",
                Rate = 20000,
                IsActive = true
            };

            var Inne = new RateType
            {
                Workplace = workplace,
                Name = "Inne",
                Rate = 0,
                IsActive = true
            };

            context.RateTypes.AddRange(
                Konsultacja,
                Zabieg,
                Inne);

            // 3. Wpisy pracy
            var entries = new List<WorkEntry>
        {
            // 2 listopada
            new()
            {
                Workplace = workplace,
                RateType = Konsultacja,
                Date = new DateTime(2026, 11, 2),
                Quantity = 5,
                RateSnapshot = 10000,
                Notes = "Konsultacje"
            },
            new()
            {
                Workplace = workplace,
                RateType = Zabieg,
                Date = new DateTime(2026, 11, 2),
                Quantity = 2,
                RateSnapshot = 20000,
                Notes = "Zabiegi"
            },

            // 3 listopada
            new()
            {
                Workplace = workplace,
                RateType = Konsultacja,
                Date = new DateTime(2026, 11, 3),
                Quantity = 4,
                RateSnapshot = 15000,
                Notes = "Konsultacje"
            },
            new()
            {
                Workplace = workplace,
                RateType = Zabieg,
                Date = new DateTime(2026, 11, 3),
                Quantity = 1,
                RateSnapshot = 30000,
                Notes = "Zabieg – indywidualna stawka"
            },

            // 5 listopada
            new()
            {
                Workplace = workplace,
                RateType = Inne,
                Date = new DateTime(2026, 11, 5),
                Quantity = 6,
                RateSnapshot = 18000,
                Notes = "Zabieg macania glowa"
            },

            
        };

            context.WorkEntries.AddRange(entries);

            await context.SaveChangesAsync();
        }
    }
}
