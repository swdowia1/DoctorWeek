using DoctorPraca.Dialogs;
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

        private readonly int _workplaceId;
        private readonly DateTime _dateFrom;
        private readonly DateTime _dateTo;

        public WorkplaceReportWindow(
            WorkplaceService workplaceService,
            int workplaceId,
            DateTime dateFrom,
            DateTime dateTo)
        {
            CultureInfo.CurrentCulture = new CultureInfo("pl-PL");
            CultureInfo.CurrentUICulture = new CultureInfo("pl-PL");
            InitializeComponent();

            _workplaceService = workplaceService;
            _workplaceId = workplaceId;
            _dateFrom = dateFrom.Date;
            _dateTo = dateTo.Date;

            Loaded += WorkplaceReportWindow_Loaded;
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
                    _workplaceId,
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

                            // Ilość przechowywana w minutach
                            Time = TimeSpan
                                .FromMinutes(x.Quantity)
                                .ToString(@"hh\:mm"),

                            // Stawka historyczna przechowywana w groszach
                            HistoricalRate = x.RateSnapshot / 100m,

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
    }

   
}
