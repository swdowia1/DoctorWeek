using DoctorPraca.Dialogs;
using DoctorPraca.Model;
using DoctorPraca.Services;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Xml.Linq;

namespace DoctorPraca.VM
{
    /// <summary>
    /// Interaction logic for WorkplaceWindow.xaml
    /// </summary>
    public partial class WorkplaceWindow : Window
    {
        private readonly Workplace _workplace;
        private readonly WorkplaceService _workEntryService;

        private DateTime _selectedDate;

        public WorkplaceWindow(
            Workplace workplace,
            WorkplaceService workEntryService)
        {
            InitializeComponent();

            _workplace = workplace;
            _workEntryService = workEntryService;

            _selectedDate = DateTime.Today;

            Title = $"DoctorPraca - {_workplace.Name}";

            Loaded += async (_, _) => await LoadDayAsync();
        }

        // ==========================================
        // ŁADOWANIE DANYCH DNIA
        // ==========================================

        private async Task LoadDayAsync()
        {
            var culture = new CultureInfo("pl-PL");

            DataTextBlock.Text = _selectedDate.ToString(
                "dddd, dd.MM.yyyy",
                culture);

            var entries = await _workEntryService.GetByDateAsync(
                _workplace.Id,
                _selectedDate);

            var rows = entries.Select(x => new DailyWorkRow
            {
                WorkType = x.RateType?.Name ?? "Brak nazwy",
                Quantity = x.Quantity,
                HistoricalRate = x.RateSnapshot / 100m,
                Description = x.Notes ?? x.RateType?.Name ?? "",
                Amount = x.Quantity*(x.RateSnapshot / 100m)/60m,
            
            }).ToList();

            PraceDataGrid.ItemsSource = rows;

            // Liczba wykonanych prac
            LiczbaPracTextBlock.Text = rows
                .Sum(x => x.Quantity)
                .ToString();

            // Liczba różnych rodzajów prac
            RodzajePracTextBlock.Text = entries
                .Select(x => x.RateTypeId)
                .Distinct()
                .Count()
                .ToString();

            // Suma dzienna
            decimal total = rows.Sum(x => x.Amount);

            SumaTextBlock.Text = total.ToString(
                "N2",
                culture) + " zł";
        }

        // ==========================================
        // NAWIGACJA DATY
        // ==========================================

        private async void PoprzedniDzien_Click(
            object sender,
            RoutedEventArgs e)
        {
            _selectedDate = _selectedDate.AddDays(-1);

            await LoadDayAsync();
        }

        private async void NastepnyDzien_Click(
            object sender,
            RoutedEventArgs e)
        {
            _selectedDate = _selectedDate.AddDays(1);

            await LoadDayAsync();
        }

        private async void Dzisiaj_Click(
            object sender,
            RoutedEventArgs e)
        {
            _selectedDate = DateTime.Today;

            await LoadDayAsync();
        }

        private void btnInfo_Click(object sender, RoutedEventArgs e)
        {
            var window = new AddWorkWindow(
        _workplace,
        _selectedDate,
        _workEntryService);

            window.Owner = this;

            if (window.ShowDialog() == true)
            {
                _ = LoadDayAsync();
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            var window = new AddWorkWindow(
       _workplace,
       _selectedDate,
       _workEntryService);

            window.Owner = this;

            if (window.ShowDialog() == true)
            {
                _ = LoadDayAsync();
            }
        }

        // ==========================================
        // DODAWANIE PRACY
        // ==========================================

        //private async void DodajPrace_Click(
        //    object sender,
        //    RoutedEventArgs e)
        //{
        //    var window = new AddWorkWindow(
        //        _workplace,
        //        _selectedDate,
        //        _workEntryService)
        //    {
        //        Owner = this
        //    };

        //    if (window.ShowDialog() == true)
        //    {
        //        await LoadDayAsync();
        //    }
        //}
    }

}
