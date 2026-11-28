using DoctorPraca.Dialogs;
using DoctorPraca.Model;
using DoctorPraca.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
        private readonly DateTime _date;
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
          

            RateTypesItemsControl.ItemsSource = RateTypes;

            DateTextBlock.Text = _date.ToString("dd.MM.yyyy");

            Loaded += AddWorkWindow_Loaded;
        }
        private async void DurationButton_Click(
         object sender,
         RoutedEventArgs e)
        {
            if (sender is not Button button ||
              button.DataContext is not TimeOption hovered)
                return; ;

            if (button.Tag is not RateTypeItem rateType)
                return;

            DialogService.ShowWarning(rateType.Id + " " + rateType.Name + " " + hovered.Minutes);
            await _workplaceService.AddWork(_workplace.Id, _date, rateType.Id, hovered.Minutes, rateType.Description);
            DialogResult = true;
        }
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

                foreach (var rateType in rateTypes)
                {
                    RateTypes.Add(new RateTypeItem
                    {
                        Id = rateType.Id,
                        Name = rateType.Name,
                        Rate = rateType.Rate,
                        RateDisplay = rateType.Rate == 0
                            ? "Inne"
                            : $"{rateType.Rate / 100m:N2}zł/h",
                        IsCustom = rateType.Rate == 0,
                      
                        Description = string.Empty,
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

        private List<TimeOption> CreateTimeOptions()
        {
            var options = new List<TimeOption>();

            for (int minutes = 30; minutes <= 600; minutes += 30)
            {
                options.Add(new TimeOption
                {
                    Minutes = minutes,
                    Label = FormatTime(minutes)
                });
            }

            return options;
        }

        private static string FormatTime(int minutes)
        {
            int hours = minutes / 60;
            int remainingMinutes = minutes % 60;

            if (hours == 0)
                return $"{remainingMinutes} min";

            if (remainingMinutes == 0)
                return $"{hours} h";

            return $"{hours} h {remainingMinutes} min";
        }

     
        private void DurationButton_MouseEnter(object sender, MouseEventArgs e)
        {
            if (sender is not Button button ||
                button.DataContext is not TimeOption hovered)
                return;

            if (button.Tag is not RateTypeItem rateType)
                return;

            foreach (var option in rateType.TimeOptions)
                option.IsHovered = option.Minutes <= hovered.Minutes;
        }
     
        private void DurationButton_MouseLeave(object sender, MouseEventArgs e)
        {
            foreach (var rateType in RateTypes)
            {
                foreach (var option in rateType.TimeOptions)
                {
                    option.IsHovered = false;
                }
            }
        }
       

      

        private void Anuluj_Click(
            object sender,
            RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }

}
