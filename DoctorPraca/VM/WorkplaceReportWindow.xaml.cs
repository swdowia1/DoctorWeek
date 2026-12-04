 using DoctorPraca.Dialogs;
using DoctorPraca.Extensions;
using DoctorPraca.Model;
using DoctorPraca.Services;
using DoctorPraca.VMclass;
using System;
using System.Collections.Generic;
using System.Globalization;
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

namespace DoctorPraca.VM
{
    /// <summary>
    /// Interaction logic for WorkplaceReportWindow.xaml
    /// </summary>
    public partial class WorkplaceReportWindow : Window
    {
        private readonly WorkplaceService _workplaceService;

        private readonly Workplace _workplace;
        private  DateTime _dateFrom;
        private  DateTime _dateTo;

        public WorkplaceReportWindow(
            WorkplaceService workplaceService,
           Workplace workplace,
            DateTime? dateFrom=null,
            DateTime? dateTo = null)
        {
            CultureInfo.CurrentCulture = new CultureInfo("pl-PL");
            CultureInfo.CurrentUICulture = new CultureInfo("pl-PL");
            InitializeComponent();

            _workplaceService = workplaceService;
           _workplace = workplace;
            if (dateFrom == null)
            {
               dateFrom = new DateTime(
                DateTime.Now.Year,
                DateTime.Now.Month,
                1);
                dateTo = dateFrom.Value.AddMonths(1).AddDays(-1);
            }
            _dateFrom = dateFrom.Value.Date;
            _dateTo = dateTo.Value.Date;
            TitleText.Text = workplace.Name;

            DateRangeText.Text =
                $"Raport za okres: {_dateFrom.ToPolishDate()} – {_dateTo.ToPolishDate()}";
            Loaded += WorkplaceReportWindow_Loaded;
        }

        public WorkplaceReportWindow(
           WorkplaceService workplaceService,
          Workplace workplace,
           int year,
           int month)
        {
            CultureInfo.CurrentCulture = new CultureInfo("pl-PL");
            CultureInfo.CurrentUICulture = new CultureInfo("pl-PL");
            InitializeComponent();

            _workplaceService = workplaceService;
            _workplace = workplace;
            _dateFrom = new DateTime(year, month, 1);
            _dateTo = _dateFrom.AddMonths(1).AddDays(-1);

            TitleText.Text = workplace.Name;

            DateRangeText.Text =
                $"Raport za okres: {_dateFrom:dd.MM.yyyy} – {_dateTo:dd.MM.yyyy}";
            Loaded += WorkplaceReportWindow_Loaded;
        }
        private void SetMonth(DateTime date)
        {
            _dateFrom = new DateTime(date.Year, date.Month, 1);
            _dateTo = _dateFrom.AddMonths(1).AddDays(-1);

            TitleText.Text = _dateFrom.ToPolishDate();
            DateRangeText.Text = $"{_dateFrom.ToPolishDate()} - {_dateTo.ToPolishDate()}";
        }

        private async Task PreviousMonth()
        {
            SetMonth(_dateFrom.AddMonths(-1));
            await LoadReportAsync();
        }

        private async Task NextMonth()
        {
            SetMonth(_dateFrom.AddMonths(1));
            await LoadReportAsync();
        }
        private async void WorkplaceReportWindow_Loaded(
            object sender,
            RoutedEventArgs e)
        {
            await LoadReportAsync();
        }

        private async Task LoadReportAsync()
        {
            try
            {
                // Pobranie wpisów z serwisu
                var entries = await _workplaceService.GetWorkEntriesAsync(
                    _workplace.Id,
                    _dateFrom,
                    _dateTo);

                // Grupowanie wpisów według dni
                var days = entries
                    .GroupBy(x => x.Date.Date)
                    .OrderBy(x => x.Key)
                    .Select(group => new DailyReportGroup
                    {
                        Date = group.Key,

                        // Suma zarobku za dany dzień
                        TotalAmount = group.Sum(x => x.TotalAmount),

                        Entries = group.Select(x => new DailyReportEntry
                        {
                            WorkType = x.RateType?.Name ?? "Inne",
                            WorkId = x.Id,
                            // Ilość przechowywana w minutach
                            Quantity = x.Quantity,

                            // Stawka historyczna przechowywana w groszach
                            HistoricalRate = x.RateSnapshot,

                            Description = x.Notes ?? "",

                            Amount = x.TotalAmount

                        }).ToList()

                    })
                    .ToList();

                // Wyświetlenie danych
                DaysItemsControl.ItemsSource = days;

                // Suma za cały okres
                TotalAmountText.Text = entries
                    .Sum(x => x.TotalAmount)
                    .ToString("N2") + " zł";
            }
            catch (Exception ex)
            {
                DialogService.ShowError(
                    $"Nie udało się pobrać raportu.\n{ex.Message}");
            }
        }
        private async void DeleteEntry_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button button ||
                button.Tag is not int entryId)
                return;

            bool confirmed = DialogService.ShowQuestion(
                "Czy na pewno chcesz usunąć ten wpis pracy?");

            if (!confirmed)
                return;

            try
            {
               // await _workEntryService.DeleteAsync(entryId);
                await _workplaceService.DeleteWorkAsync(entryId);

                await LoadReportAsync();

                DialogService.ShowInfo("Wpis został usunięty.");
            }
            catch (Exception ex)
            {
                DialogService.ShowError(
                    $"Nie udało się usunąć wpisu.\n{ex.Message}");
            }
        }
        private async void btnNext_Click(object sender, RoutedEventArgs e)
        {
            await NextMonth();
       
        }

        private async void btnPrev_Click(object sender, RoutedEventArgs e)
        {
            await PreviousMonth();
        }
    }

   
}
