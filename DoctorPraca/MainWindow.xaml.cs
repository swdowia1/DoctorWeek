using DoctorPraca.Dialogs;
using DoctorPraca.Model;
using DoctorPraca.Services;
using DoctorPraca.VM;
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

            public MainWindow(WorkplaceService workplaceService)
            {
                InitializeComponent();

                _workplaceService = workplaceService;
          


                Loaded += MainWindow_Loaded;
            
            //if (DialogService.ShowQuestion("Czy na pewno chcesz usunąć przychodnię?"))
            //{
            //    DialogService.ShowInfo("Dane zostały zapisane.");
            //}
        }

            private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
            {
                await LoadWorkplacesAsync();
            //await _workplaceService.DeleteAsync(2);
          
        }
        private async Task LoadWorkplacesAsync()
        {
            try
            {
                dgWorkplaces.ItemsSource =
                    await _workplaceService.GetAllAsync();
            }
            catch (Exception ex)
            {
                DialogService.ShowError(
                    $"Nie udało się pobrać listy przychodni.\n{ex.Message}");
            }
        }

        private void dgWorkplaces_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (dgWorkplaces.SelectedItem is not Workplace workplace)
                return;

            var window = new WorkplaceWindow(
                workplace,
                _workplaceService)
            {
                Owner = this
            };

            bool? result = window.ShowDialog();

            if (result == true)
                _ = LoadWorkplacesAsync();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            string folder = System.IO.Path.Combine(
    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
    "DoctorPraca");

            // Utwórz katalog, jeśli nie istnieje
            Directory.CreateDirectory(folder);

            // Otwórz w Eksploratorze Windows
            Process.Start(new ProcessStartInfo
            {
                FileName = folder,
                UseShellExecute = true
            });
        }

       
    }
    }
