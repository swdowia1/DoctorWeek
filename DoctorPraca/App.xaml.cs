using DoctorPraca.Data;
using DoctorPraca.Model;
using DoctorPraca.Services;
using Microsoft.EntityFrameworkCore;
using System.Configuration;
using System.Data;
using System.IO;
using System.Windows;

namespace DoctorPraca
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override async void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            string folder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "DoctorPraca");

            Directory.CreateDirectory(folder);

            string databasePath = Path.Combine(folder, "DoctorPraca.db");

            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseSqlite($"Data Source={databasePath}")
                .Options;

            var context = new AppDbContext(options);

            // Aktualizacja struktury bazy zgodnie z migracjami
            context.Database.Migrate();
            // Dane testowe
            await SeedData.InitializeAsync(context);
            var workplaceService = new WorkplaceService(context);

            var window = new MainWindow(workplaceService);

            MainWindow = window;
            window.Show();
        }
    }

}
