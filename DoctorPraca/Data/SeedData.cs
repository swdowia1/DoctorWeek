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
            DateTime startDate = DateTime.Now;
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
                Inne,
                Konsultacja,
                Zabieg
                );
            
            // 3. Wpisy pracy
            var entries = new List<WorkEntry>
        {
            // 2 listopada
            new()
            {
                Workplace = workplace,
                RateType = Konsultacja,
                Date = startDate,
                Quantity = 300,
                RateSnapshot = 10000,
                Notes = "Konsultacje"
            },
            
            
        };

            context.WorkEntries.AddRange(entries);

            await context.SaveChangesAsync();
        }
    }
}
