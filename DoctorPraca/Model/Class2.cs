using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DoctorPraca.Model
{
  

    public static class DatabaseInitializer
    {
        public static async Task InitializeAsync()
        {
            string folder = Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder.LocalApplicationData),
                "DoctorEarnings");

            Directory.CreateDirectory(folder);

            string databasePath = Path.Combine(
                folder,
                "DoctorEarnings.db");

            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseSqlite($"Data Source={databasePath}")
                .Options;

            await using var db = new AppDbContext(options);

            await db.Database.MigrateAsync();
        }
    }
}
