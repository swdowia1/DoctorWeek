using DoctorPraca.Model;
using DoctorPraca.Services;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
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
using System.Xml.Linq;

namespace DoctorPraca.VM
{
    /// <summary>
    /// Interaction logic for WorkplaceWindow.xaml
    /// </summary>
    public partial class WorkplaceWindow : Window
    {
        private readonly WorkplaceService _service;
        private readonly Workplace _workplace;

        public WorkplaceWindow(
            Workplace workplace,
            WorkplaceService service)
        {
            InitializeComponent();

            _workplace = workplace;
            _service = service;
            this.Title = _workplace.Name;

           
        }

        private async void Button_Click(object sender, RoutedEventArgs e)
        {
            try
            {
               
                string html = await _service
                    .GenerateHtmlReportAsync(_workplace.Id);

                await File.WriteAllTextAsync(
                    "dane.html",
                    html,
                    new UTF8Encoding(true));

                MessageBox.Show(
                    "Raport HTML został wygenerowany.",
                    "Eksport zakończony",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Nie udało się wygenerować raportu:\n{ex.Message}",
                    "Błąd eksportu",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }
    }
}
