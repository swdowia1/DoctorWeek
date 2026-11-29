using DoctorPraca.Dialogs;
using DoctorPraca.Services;
using System;
using System.Collections.Generic;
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
    public partial class AddWorkplaceWindow : Window
    {
        private readonly WorkplaceService _workplaceService;

        public AddWorkplaceWindow(WorkplaceService workplaceService)
        {
            InitializeComponent();

            _workplaceService = workplaceService;

            Loaded += (_, _) => NameTextBox.Focus();
        }

        private async void Zapisz_Click(object sender, RoutedEventArgs e)
        {
            string name = NameTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                DialogService.ShowWarning("Podaj nazwę przychodni.");
                NameTextBox.Focus();
                return;
            }

            try
            {
                await _workplaceService.AddWorkplaceAsync(
                    name,
                    AddressTextBox.Text,
                    NotesTextBox.Text);

                DialogService.ShowInfo("Przychodnia została dodana.");

                DialogResult = true;
            }
            catch (Exception ex)
            {
                DialogService.ShowError(
                    $"Nie udało się dodać przychodni.\n{ex.Message}");
            }
        }

        private void Anuluj_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}
