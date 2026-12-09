using DoctorPraca.Dialogs;
using DoctorPraca.Extensions;
using DoctorPraca.Model;
using DoctorPraca.Services;
using DoctorPraca.VMclass;

using System.Globalization;

using System.Windows;
using System.Windows.Controls;
using static System.Runtime.InteropServices.JavaScript.JSType;


namespace DoctorPraca.VM
{
    /// <summary>
    /// Interaction logic for WorkplaceWindow.xaml
    /// </summary>
    public partial class WorkplaceWindow : Window
    {
        private readonly Workplace _workplace;
        private readonly WorkplaceService _Service;

        private DateTime _selectedDate;

        public WorkplaceWindow(
            Workplace workplace,
            WorkplaceService workEntryService)
        {
            InitializeComponent();

            _workplace = workplace;
            _Service = workEntryService;

            _selectedDate = DateTime.Today;

            Title = $"DoctorPraca - {_workplace.Name}";

            Loaded += async (_, _) => await LoadDayAsync();
        }
        private async void UsunPrace_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button button ||
        button.DataContext is not DailyWorkRow row)
                return;

            if (!DialogService.ShowQuestion(
                $"Czy na pewno chcesz usunąć wpis?\n\n{row.WorkType}\n{row.Description}",
                "Usuwanie wpisu"))
                return;

            try
            {
                await _Service.DeleteWorkAsync(row.Id);

                await LoadDayAsync();

               
            }
            catch (Exception ex)
            {
                DialogService.ShowError($"Nie udało się usunąć wpisu.\n{ex.Message}");
            }
        }
        // ==========================================
        // ŁADOWANIE DANYCH DNIA
        // ==========================================

        private async Task LoadDayAsync()
        {
            var culture = new CultureInfo("pl-PL");

            DataTextBlock.Text = _selectedDate.ToPolishDate();

            var entries = await _Service.GetByDateAsync(
                _workplace.Id,
                _selectedDate);

            var rows = entries.Select(x => new DailyWorkRow
            {
                Id = x.Id,
                WorkType = x.RateType?.Name ?? "Brak nazwy",
                Quantity = x.Quantity,
                HistoricalRate = x.RateSnapshot,
                Description = x.Notes ?? x.RateType?.Name ?? "",
                Amount = x.TotalAmount,
            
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
        _Service);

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
       _Service);

            window.Owner = this;

            if (window.ShowDialog() == true)
            {
                _ = LoadDayAsync();
            }
        }

        private void btnMonthCurrent_Click(object sender, RoutedEventArgs e)
        {
            DateTime dateFrom = new DateTime(
                _selectedDate.Year,
                _selectedDate.Month,
                1);
            DateTime dateTo = dateFrom.AddMonths(1).AddDays(-1);
            var window = new WorkplaceReportWindow(
    _Service,
    _workplace,DateTime.Now.Year,DateTime.Now.Month);

            window.Owner = this;
            window.ShowDialog();
        }

        private void btnAddPayment_Click(object sender, RoutedEventArgs e)
        {
            var window = new RateTypesWindow(_Service, _workplace)
            {
                Owner = this
            };

            window.ShowDialog();
        }

        private void btnPlan_Click(object sender, RoutedEventArgs e)
        {
            var window = new WorkScheduleWindow(_Service, _workplace)
            {
                Owner = this
            };

            window.ShowDialog();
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
