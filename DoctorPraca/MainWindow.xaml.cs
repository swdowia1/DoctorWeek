using DoctorPraca.Dialogs;
using DoctorPraca.Model;
using DoctorPraca.Services;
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
            
            if (DialogService.ShowQuestion("Czy na pewno chcesz usunąć przychodnię?"))
            {
                DialogService.ShowInfo("Dane zostały zapisane.");
            }
        }

            private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
            {
                await AddTestWorkplaceAsync();
            }

            private async Task AddTestWorkplaceAsync()
            {
                var workplace = new Workplace
                {
                    Name = "Przychodnia Centrum",
                    Address = "Warszawa",
                    Notes = "Praca w poniedziałki"
                };

                await _workplaceService.AddAsync(workplace);
            }
        }
    }
