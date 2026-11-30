using DoctorPraca.Data;
using DoctorPraca.Model;
using DoctorPraca.Services;
using Microsoft.EntityFrameworkCore;
using System.Configuration;
using System.Data;
using System.IO;
using System.Net.Http;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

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

            #region wywal
            //using HttpClient client = await NewMethod();


            #endregion


            //Resources.Add(typeof(Button), buttonStyle);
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
            // Całkowite usunięcie bazy
            //todo nowa baza przy pierwszym uruchomieniu
            await context.Database.EnsureDeletedAsync();
            context.Database.Migrate();
            await SeedData.InitializeAsync(context);



            var workplaceService = new WorkplaceService(context);

            var window = new MainWindow(workplaceService);

            MainWindow = window;

            window.Show();
        }

        private static async Task<HttpClient> NewMethod()
        {
            string nip = "5212953687";
            string date = DateTime.Today.ToString("yyyy-MM-dd");

            string url =
                $"https://wykazpodatnikowvat.mf.gov.pl/api/search/nip/{nip}?date={date}";
            var client = new HttpClient();

            var response = await client.GetAsync(url);

            string json = await response.Content.ReadAsStringAsync();
            return client;
        }
    }

}
