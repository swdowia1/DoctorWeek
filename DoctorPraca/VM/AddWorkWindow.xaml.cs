using DoctorPraca.Dialogs;
using DoctorPraca.Extensions;
using DoctorPraca.Model;
using DoctorPraca.Services;
using DoctorPraca.VMclass;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
    public partial class AddWorkWindow : Window
    {
        private readonly Workplace _workplace;
        private  DateTime _date;
        private readonly WorkplaceService _workplaceService;

        public ObservableCollection<RateTypeItem> RateTypes { get; } = new();

       

        public AddWorkWindow(
            Workplace workplace,
            DateTime date,
            WorkplaceService workplaceService)
        {
            InitializeComponent();

            _workplace = workplace;
            _date = date.Date;
            _workplaceService = workplaceService;

            // Czas dla sekcji Inne
            WorkCalendar.SelectedDate = date;
            WorkCalendar.DisplayDate = date;

            UpdateSelectedDate(date);

            // Powiązanie listy z XAML
            RateTypesItemsControl.ItemsSource = RateTypes;

            // Powiązanie okna z właściwością OtherWork
            DataContext = this;

            DateTextBlock.Text = _date.ToPolishDate();

            Loaded += AddWorkWindow_Loaded;
        }
        private void UpdateSelectedDate(DateTime date)
        {
            DateTextBlock.Text = date.ToPolishDate();
        }
        private void WorkCalendar_SelectedDatesChanged(
    object sender,
    SelectionChangedEventArgs e)
        {
            if (WorkCalendar.SelectedDate is DateTime selectedDate)
            {
                UpdateSelectedDate(selectedDate);

                // Tutaj aktualizujemy datę dodawanej pracy
                _date = selectedDate;
            }
        }
        // =========================================
        // POBIERANIE RODZAJÓW PRACY
        // =========================================

        private async void AddWorkWindow_Loaded(
            object sender,
            RoutedEventArgs e)
        {
            await LoadRateTypesAsync();
        }

        private async Task LoadRateTypesAsync()
        {
            try
            {
                var rateTypes = await _workplaceService
                    .GetActiveRateTypesAsync(_workplace.Id);

                RateTypes.Clear();

                foreach (var rateType in rateTypes.Where(x => x.Rate > 0))
                {
                    RateTypes.Add(new RateTypeItem
                    {
                        Id = rateType.Id,
                        Name = rateType.Name,
                        Rate = rateType.Rate,
                        ColorHex = rateType.ColorHex,
                        RateDisplay = $"{rateType.Rate:N2} zł/h",
                        SelectedTimeLabel = "1 h",
                        TimeOptions = CreateTimeOptions()
                    });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Nie udało się pobrać typów pracy:\n{ex.Message}",
                    "Błąd",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        // =========================================
        // GENEROWANIE CZASU
        // =========================================

        private List<TimeOption> CreateTimeOptions()
        {
            var options = new List<TimeOption>();

            for (decimal minutes = 0.5m; minutes <= 10; minutes += 0.5m)
            {
                options.Add(new TimeOption
                {
                    Ilosc = minutes,
                    Label = minutes.ToString("0.#", CultureInfo.GetCultureInfo("pl-PL"))
                });
            }

            return options;
        }


        // =========================================
        // ZWYKŁE RODZAJE PRACY
        // =========================================

        private async void DurationButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (sender is not Button button ||
                button.DataContext is not TimeOption selected)
                return;

            if (button.Tag is not RateTypeItem rateType)
                return;

            try
            {
                await _workplaceService.AddWork(
                    _workplace.Id,
                    _date,
                    rateType.Id,
                    selected.Ilosc);

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Nie udało się zapisać pracy:\n{ex.Message}",
                    "Błąd",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }
      

       

        

       
        // =========================================
        // PODŚWIETLANIE CZASU - ZWYKŁE POZYCJE
        // =========================================

        private void DurationButton_MouseEnter(
            object sender,
            MouseEventArgs e)
        {
            if (sender is not Button button ||
                button.DataContext is not TimeOption hovered ||
                button.Tag is not RateTypeItem rateType)
                return;

            foreach (var option in rateType.TimeOptions)
                option.IsHovered = option.Ilosc <= hovered.Ilosc;
        }

        private void DurationButton_MouseLeave(
            object sender,
            MouseEventArgs e)
        {
            foreach (var rateType in RateTypes)
            {
                foreach (var option in rateType.TimeOptions)
                    option.IsHovered = false;
            }
        }

        // =========================================
        // ANULOWANIE
        // =========================================

        private void Anuluj_Click(
            object sender,
            RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            AppCloseService.ConfirmCloseApplication();
        }

        private async void Button_Click_1(object sender, RoutedEventArgs e)
        {
            string name = IndividualWorkNameTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                DialogService.ShowWarning("Podaj nazwę pracy.");
                return;
            }

            if (!decimal.TryParse(
                IndividualWorkAmountTextBox.Text.Replace(',', '.'),
                System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture,
                out decimal amount) || amount <= 0)
            {
                DialogService.ShowWarning("Podaj prawidłową kwotę.");
                return;
            }
           await _workplaceService.AddWorkOther(_workplace.Id, _date, name, 1, (int)(amount));
            DialogResult = true;
            Close();
        }

        
    }

}
