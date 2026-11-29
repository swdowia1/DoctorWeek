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
        public static async Task InitializeAsyncooo(AppDbContext context)
        {
            // Nie dodawaj ponownie danych testowych.
            if (await context.Workplaces.AnyAsync(
                x => x.Name == "Przychodnia Testowa"))
            {
                return;
            }

            var workplace = new Workplace
            {
                Name = "Przychodnia Testowa",
                Address = "Warszawa",
                Notes = "Dane testowe"
            };

            // Cennik
            var konsultacja = new RateType
            {
                Workplace = workplace,
                Name = "Konsultacja",
                Rate = 10000
            };

            var zabieg = new RateType
            {
                Workplace = workplace,
                Name = "Zabieg",
                Rate = 20000
            };

            var kontrola = new RateType
            {
                Workplace = workplace,
                Name = "Wizyta kontrolna",
                Rate = 8000
            };

            var inne = new RateType
            {
                Workplace = workplace,
                Name = "Inne",
                Rate = 0
            };

            context.Workplaces.Add(workplace);

            context.RateTypes.AddRange(
                konsultacja,
                zabieg,
                kontrola,
                inne
            );

            var today = DateTime.Today;

            var entries = new List<WorkEntry>();

            // Ostatnie 30 dni.
            // Niektóre dni celowo pozostają bez wpisów.
            entries.AddRange(new[]
            {
                // Dzisiaj
                CreateEntry(workplace, konsultacja, today, 300, 10000, "Konsultacje"),
                CreateEntry(workplace, zabieg, today, 150, 20000, "Zabiegi"),
                CreateEntry(workplace, kontrola, today, 60, 8000, "Kontrole"),

                // Wczoraj
                CreateEntry(workplace, konsultacja, today.AddDays(-1), 240, 10000, "Konsultacje"),
                CreateEntry(workplace, zabieg, today.AddDays(-1), 180, 20000, "Zabiegi"),

                // 2 dni temu
                CreateEntry(workplace, konsultacja, today.AddDays(-2), 180, 10000, "Konsultacje"),
                CreateEntry(workplace, kontrola, today.AddDays(-2), 120, 8000, "Kontrole"),

                // 4 dni temu
                CreateEntry(workplace, zabieg, today.AddDays(-4), 330, 20000, "Zabiegi"),
                CreateEntry(workplace, konsultacja, today.AddDays(-4), 120, 10000, "Konsultacje"),

                // 5 dni temu
                CreateEntry(workplace, konsultacja, today.AddDays(-5), 300, 10000, "Konsultacje"),
                CreateEntry(workplace, zabieg, today.AddDays(-5), 120, 20000, "Zabiegi"),

                // 7 dni temu
                CreateEntry(workplace, kontrola, today.AddDays(-7), 90, 8000, "Kontrole"),
                CreateEntry(workplace, konsultacja, today.AddDays(-7), 240, 10000, "Konsultacje"),

                // 8 dni temu
                CreateEntry(workplace, zabieg, today.AddDays(-8), 240, 20000, "Zabiegi"),

                // 10 dni temu
                CreateEntry(workplace, konsultacja, today.AddDays(-10), 360, 10000, "Konsultacje"),
                CreateEntry(workplace, kontrola, today.AddDays(-10), 120, 8000, "Kontrole"),

                // 11 dni temu
                CreateEntry(workplace, zabieg, today.AddDays(-11), 300, 20000, "Zabiegi"),
                CreateEntry(workplace, konsultacja, today.AddDays(-11), 180, 10000, "Konsultacje"),

                // 13 dni temu
                CreateEntry(workplace, konsultacja, today.AddDays(-13), 240, 10000, "Konsultacje"),

                // 14 dni temu
                CreateEntry(workplace, zabieg, today.AddDays(-14), 360, 20000, "Zabiegi"),
                CreateEntry(workplace, kontrola, today.AddDays(-14), 90, 8000, "Kontrole"),

                // 16 dni temu
                CreateEntry(workplace, konsultacja, today.AddDays(-16), 300, 10000, "Konsultacje"),
                CreateEntry(workplace, zabieg, today.AddDays(-16), 120, 20000, "Zabiegi"),

                // 18 dni temu
                CreateEntry(workplace, kontrola, today.AddDays(-18), 180, 8000, "Kontrole"),

                // 20 dni temu
                CreateEntry(workplace, konsultacja, today.AddDays(-20), 360, 10000, "Konsultacje"),
                CreateEntry(workplace, zabieg, today.AddDays(-20), 240, 20000, "Zabiegi"),

                // 22 dni temu
                CreateEntry(workplace, konsultacja, today.AddDays(-22), 180, 10000, "Konsultacje"),

                // 24 dni temu
                CreateEntry(workplace, zabieg, today.AddDays(-24), 300, 20000, "Zabiegi"),
                CreateEntry(workplace, kontrola, today.AddDays(-24), 120, 8000, "Kontrole"),

                // 26 dni temu
                CreateEntry(workplace, konsultacja, today.AddDays(-26), 240, 10000, "Konsultacje"),

                // 28 dni temu
                CreateEntry(workplace, zabieg, today.AddDays(-28), 180, 20000, "Zabiegi"),
                CreateEntry(workplace, konsultacja, today.AddDays(-28), 300, 10000, "Konsultacje")
            });

            context.WorkEntries.AddRange(entries);

            await context.SaveChangesAsync();
        }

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
            DateTime startDate = DateTime.Now;
            // 1. Przychodnia
            var workplace = new Workplace
            {
                Name = "Przychodnia Testowa",
                Address = "Warszawa",
                Notes = "Dane testowe"
            };

            context.Workplaces.Add(workplace);

            // 2. Cennik
            var Konsultacja = new RateType
            {
                Workplace = workplace,
                Name = "Konsultacja",
                Rate = 10000
            };

            var Zabieg = new RateType
            {
                Workplace = workplace,
                Name = "Zabieg",
                Rate = 20000
            };

            var Inne = new RateType
            {
                Workplace = workplace,
                Name = "Inne",
                Rate = 0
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
                Date = startDate.AddDays(-12),
                Quantity = 6,
                RateSnapshot = 10000,
                Notes = "Konsultacje"
            },
             new()
            {
                Workplace = workplace,
                RateType = Konsultacja,
                Date = startDate.AddDays(-1),
                Quantity = 6,
                RateSnapshot = 10000,
                Notes = "Konsultacje"
            },
             new()
            {
                Workplace = workplace,
                RateType = Inne,
                Date = startDate,
                Quantity = 1,
                RateSnapshot = 10000,
                Notes = "Kamienie"
            },


        };

            context.WorkEntries.AddRange(entries);

            await context.SaveChangesAsync();
        }
    }
}
