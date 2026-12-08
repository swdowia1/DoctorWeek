using DoctorPraca.Dialogs;
using DoctorPraca.Model;
using DoctorPraca.Services;
using DoctorPraca.VM;
using Microsoft.Win32;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace DoctorPraca
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly WorkplaceService _workplaceService;
        private string _exportCatalog="Backup";

        public MainWindow(WorkplaceService workplaceService)
        {
            InitializeComponent();
            Directory.CreateDirectory(_exportCatalog);

            _workplaceService = workplaceService;
        }

        private async void MainWindow_Loaded(
            object sender,
            RoutedEventArgs e)
        {
            await LoadWorkplacesAsync();
        }

        // Pobieranie przychodni i statystyk
        private async Task LoadWorkplacesAsync()
        {
            try
            {
                var workplaces = await _workplaceService.GetAllAsync();

                decimal weekTotal = 0;
                decimal monthTotal = 0;

                foreach (var workplace in workplaces)
                {
                    workplace.Activity =
                        await _workplaceService.GetWorkplaceActivityAsync(
                            workplace.Id);

                    weekTotal += workplace.Activity.WeekCount;
                    monthTotal += workplace.Activity.MonthCount;
                }

                WorkplacesItemsControl.ItemsSource = workplaces;

                TotalWorkplacesText.Text = workplaces.Count.ToString();
                WeekCountText.Text = weekTotal.ToString();
                MonthCountText.Text = monthTotal.ToString();
            }
            catch (Exception ex)
            {
                DialogService.ShowError(
                    $"Nie udało się pobrać przychodni.\n{ex.Message}");
            }
        }
        private async void ExportXml_Click(object sender, RoutedEventArgs e)
        {
         
            string FileName = System.IO.Path.Combine(_exportCatalog, $"DoctorPraca_{DateTime.Now:yyyy-MM-dd}.xml");
           
            try
            {
                await _workplaceService.ExportToXmlAsync(FileName);

                DialogService.ShowInfo(
                    "Eksport bazy danych zakończony pomyślnie.");
                Process.Start(new ProcessStartInfo
                {
                    FileName = _exportCatalog,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                DialogService.ShowError(
                    $"Błąd eksportu bazy danych: {ex.Message}");
            }
        }
        // Dodawanie przychodni
        private async void Button_Click_1(
            object sender,
            RoutedEventArgs e)
        {
            var window = new AddWorkplaceWindow(_workplaceService)
            {
                Owner = this
            };

            window.ShowDialog();

            await LoadWorkplacesAsync();
        }

        // Dwukrotne kliknięcie karty
        private void WorkplaceCard_MouseLeftButtonDown(
            object sender,
            MouseButtonEventArgs e)
        {
            //if (e.ClickCount != 2)
            //    return;

            if (sender is not FrameworkElement element ||
                element.DataContext is not Workplace workplace)
                return;

            OpenWorkplace(workplace);
        }

        // Otwarcie szczegółów przychodni
        private async void OpenWorkplace(Workplace workplace)
        {
            // Tutaj wywołaj swoje dotychczasowe okno szczegółów.
            // Przykład, jeśli Twoje okno nazywa się WorkplaceWindow:
            //
            var window = new WorkplaceWindow(
                
                workplace, _workplaceService)
            {
                Owner = this
            };

             window.ShowDialog();

          
                await LoadWorkplacesAsync();
         

        }

        // Dezaktywacja przychodni
        private async void UsunPrzychodnie_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (sender is not FrameworkElement element ||
                element.Tag is not int workplaceId)
                return;
            if(DialogService.ShowQuestion("Czy na pewno chcesz dezaktywować tę przychodnię?") != true)
                return;
            
            try
            {
                await _workplaceService.DeleteAllAsync(workplaceId);

                await LoadWorkplacesAsync();
            }
            catch (Exception ex)
            {
                DialogService.ShowError(
                    $"Nie udało się dezaktywować przychodni.\n{ex.Message}");
            }
        }



        private async void EdytujNazwePrzychodni_Click(object sender, RoutedEventArgs e)
        {

            if (sender is Button button && button.Tag is Workplace workplace)
            {
                // Masz dostęp do całego obiektu
                int workPlaceId = workplace.Id;
                string name = workplace.Name;

                string? newName = DialogService.ShowInput(
       "Podaj nową nazwę przychodni:",
      name,
       "Zmiana nazwy przychodni");

                if (newName == null)
                    return;

               bool result= await _workplaceService.ChangeNameWorkPlace(workPlaceId, newName);
                if(result)
                    await LoadWorkplacesAsync();

            }
        }
    }
}
