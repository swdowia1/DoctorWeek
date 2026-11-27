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
            var consultation = new RateType
            {
                Workplace = workplace,
                Name = "Konsultacja",
                Rate = 15000,
                IsActive = true
            };

            var treatment = new RateType
            {
                Workplace = workplace,
                Name = "Zabieg",
                Rate = 20000,
                IsActive = true
            };

            var workingHour = new RateType
            {
                Workplace = workplace,
                Name = "Godzina pracy",
                Rate = 18000,
                IsActive = true
            };

            context.RateTypes.AddRange(
                consultation,
                treatment,
                workingHour);

            // 3. Wpisy pracy
            var entries = new List<WorkEntry>
        {
            // 2 listopada
            new()
            {
                Workplace = workplace,
                RateType = consultation,
                Date = new DateTime(2026, 11, 2),
                Quantity = 5,
                RateSnapshot = 15000,
                TotalAmount = 750m,
                Notes = "Konsultacje"
            },
            new()
            {
                Workplace = workplace,
                RateType = treatment,
                Date = new DateTime(2026, 11, 2),
                Quantity = 2,
                RateSnapshot = 20000,
                TotalAmount = 400m,
                Notes = "Zabiegi"
            },

            // 3 listopada
            new()
            {
                Workplace = workplace,
                RateType = consultation,
                Date = new DateTime(2026, 11, 3),
                Quantity = 4,
                RateSnapshot = 15000,
                TotalAmount = 600m,
                Notes = "Konsultacje"
            },
            new()
            {
                Workplace = workplace,
                RateType = treatment,
                Date = new DateTime(2026, 11, 3),
                Quantity = 1,
                RateSnapshot = 30000,
                TotalAmount = 300m,
                Notes = "Zabieg – indywidualna stawka"
            },

            // 5 listopada
            new()
            {
                Workplace = workplace,
                RateType = workingHour,
                Date = new DateTime(2026, 11, 5),
                Quantity = 6,
                RateSnapshot = 18000,
                TotalAmount = 1080m,
                Notes = "Godziny pracy"
            },

            // 6 listopada – inna stawka niż w cenniku
            new()
            {
                Workplace = workplace,
                RateType = consultation,
                Date = new DateTime(2026, 11, 6),
                Quantity = 3,
                RateSnapshot = 17000,
                TotalAmount = 510m,
                Notes = "Konsultacje – zmieniona stawka"
            }
        };

            context.WorkEntries.AddRange(entries);

            await context.SaveChangesAsync();
        }
    }
}
