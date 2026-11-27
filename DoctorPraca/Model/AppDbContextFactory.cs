using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DoctorPraca.Model
{
    public class AppDbContextFactory
     : IDesignTimeDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder =
                new DbContextOptionsBuilder<AppDbContext>();

            string folder = Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder.LocalApplicationData),
                "DoctorPraca");

            Directory.CreateDirectory(folder);

            string databasePath = Path.Combine(
                folder,
                "DoctorPraca.db");

            optionsBuilder.UseSqlite(
                $"Data Source={databasePath}");

            return new AppDbContext(optionsBuilder.Options);
        }
    }
}
