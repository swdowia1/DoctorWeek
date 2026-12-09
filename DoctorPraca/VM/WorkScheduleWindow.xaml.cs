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
    /// Interaction logic for WorkScheduleWindow.xaml
    /// </summary>
    public partial class WorkScheduleWindow : Window
    {
        private readonly WorkplaceService _service;
        private readonly int _workplaceId;
        private readonly Workplace _workplace;
        private string _currentMonth = DateTime.Now.ToString("MMMM yyyy", CultureInfo.GetCultureInfo("pl-PL"));
        private string _nextMonth = DateTime.Now.AddMonths(1).ToString("MMMM yyyy", CultureInfo.GetCultureInfo("pl-PL"));
        private List<RateTypeScheduleViewModel> _items = new();

        public WorkScheduleWindow(
            WorkplaceService workScheduleService,
            Workplace workplace)
        {
            InitializeComponent();
            btnCurrentMonth.Content = _currentMonth;
            btnCurrentNext.Content = _nextMonth;
            _service = workScheduleService;
            _workplaceId = workplace.Id;
            _workplace = workplace;

            Loaded += WorkScheduleWindow_Loaded;
        }

        private async void WorkScheduleWindow_Loaded(
            object sender, RoutedEventArgs e)
        {
            await LoadDataAsync();
        }

        private async Task LoadDataAsync()
        {
            try
            {
                // Pobranie aktywnych typów rozliczeń
                var rateTypes = await _service
                    .GetRateTypesAsync(_workplaceId);

                // Pobranie istniejącego harmonogramu
                var schedules = await _service
                    .GetWorkSchedules(_workplaceId);

                // Utworzenie obiektów widoku
                _items = rateTypes.Select(rateType =>
                {
                    string GetHours(int day)
                    {
                        var schedule = schedules.FirstOrDefault(x =>
                            x.RateTypeId == rateType.Id &&
                            x.DayOfWeek == day);

                        if (schedule == null || schedule.Quantity == 0)
                            return "";

                        return (schedule.Quantity).ToString(
                            "0.##",
                            CultureInfo.GetCultureInfo("pl-PL"));
                    }

                    return new RateTypeScheduleViewModel
                    {
                        RateType = rateType,

                        Monday = GetHours(1),
                        Tuesday = GetHours(2),
                        Wednesday = GetHours(3),
                        Thursday = GetHours(4),
                        Friday = GetHours(5),
                        Saturday = GetHours(6),
                        Sunday = GetHours(7)
                    };

                }).ToList();

                // Przekazanie listy do widoku
                ScheduleList.ItemsSource = _items;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Nie udało się pobrać harmonogramu.\n{ex.Message}",
                    "Błąd",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            DialogService.ShowError("Funkcja zapisu harmonogramu nie została jeszcze zaimplementowana.");
        }

        private void BtnReset_Click(object sender, RoutedEventArgs e)
        {
            if (DialogService.ShowQuestion("Czy na pewno chcesz zresetować harmonogram?"))
            {
                foreach (var item in _items)
                {
                    item.Monday = "";
                    item.Tuesday = "";
                    item.Wednesday = "";
                    item.Thursday = "";
                    item.Friday = "";
                    item.Saturday = "";
                    item.Sunday = "";
                }
            }
        }

        private async void btnCurrentMonth_Click(object sender, RoutedEventArgs e)
        {
            int year = DateTime.Now.Year;
            int month = DateTime.Now.Month;
            if (DialogService.ShowQuestion($"Czy wykonać aktualizacj na {_currentMonth}?\noperacja nie odwracalna"))
            {
                 await _service.UpdateWorkScheduleForMonth(_items, year, month);
                DialogService.ShowInfo($"Harmonogram został zaktualizowany na {_currentMonth}.");
            }
        }

        private async void btnCurrentNext_Click(object sender, RoutedEventArgs e)
        {
            DateTime nextMonth = DateTime.Now.AddMonths(1);
            int year = nextMonth.Year;
            int month = nextMonth.Month;
            if (DialogService.ShowQuestion($"Czy wykonać aktualizacj na {_nextMonth}?\noperacja nie odwracalna"))
            {
                await _service.UpdateWorkScheduleForMonth(_items, year, month);
                DialogService.ShowInfo($"Harmonogram został zaktualizowany na {_nextMonth}.");
            }
        }
    }

}
