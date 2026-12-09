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
        private readonly WorkplaceService _workScheduleService;
        private readonly int _workplaceId;
        private readonly Workplace _workplace;

        private List<RateTypeScheduleViewModel> _items = new();

        public WorkScheduleWindow(
            WorkplaceService workScheduleService,
            Workplace workplace)
        {
            InitializeComponent();

            _workScheduleService = workScheduleService;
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
                var rateTypes = await _workScheduleService
                    .GetRateTypesAsync(_workplaceId);

                // Pobranie istniejącego harmonogramu
                var schedules = await _workScheduleService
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

                        return (schedule.Quantity / 60m).ToString(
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
    }
}
