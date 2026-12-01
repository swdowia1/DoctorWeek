using DoctorPraca.Dialogs;
using DoctorPraca.Model;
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
    public partial class RateTypesWindow : Window
    {
        private readonly WorkplaceService _workplaceService;
        private readonly Workplace _workplace;
        private string _selectedColorHex = "#2878D0";

        public RateTypesWindow(
            WorkplaceService workplaceService,
            Workplace workplace)
        {
            InitializeComponent();

            _workplaceService = workplaceService;
            _workplace = workplace;

            txtWorkplaceName.Text = workplace.Name;

            Loaded += RateTypesWindow_Loaded;
        }
        private void Color_Checked(object sender, RoutedEventArgs e)
        {
            if (sender is RadioButton radioButton &&
                radioButton.Tag is string color)
            {
                _selectedColorHex = color;
            }
        }
        // ==========================================
        // POBIERANIE LISTY TYPÓW PŁATNOŚCI
        // ==========================================

        private async void RateTypesWindow_Loaded(
            object sender,
            RoutedEventArgs e)
        {
            await LoadRateTypesAsync();
        }

        private async Task LoadRateTypesAsync()
        {
            dgRateTypes.ItemsSource =
                await _workplaceService.GetRateTypesAsync(_workplace.Id);
        }

        // ==========================================
        // ZAPISYWANIE ZMIAN
        // ==========================================

        private async void Zapisz_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (sender is not Button button ||
                button.DataContext is not RateType rateType)
                return;

            // Zatwierdź edycję komórki i wiersza
            dgRateTypes.CommitEdit(DataGridEditingUnit.Cell, true);
            dgRateTypes.CommitEdit(DataGridEditingUnit.Row, true);

            if (string.IsNullOrWhiteSpace(rateType.Name))
            {
                DialogService.ShowWarning("Podaj nazwę typu płatności.");
                return;
            }

            if (rateType.Rate <= 0)
            {
                DialogService.ShowWarning("Kwota musi być większa od zera.");
                return;
            }

            try
            {
                await _workplaceService.UpdateRateTypeAsync(rateType);

                DialogService.ShowInfo("Zapisano zmiany.");

                await LoadRateTypesAsync();
            }
            catch (Exception ex)
            {
                DialogService.ShowError(
                    $"Nie udało się zapisać zmian.\n{ex.Message}");
            }
        }

        // ==========================================
        // USUWANIE TYPU PŁATNOŚCI
        // ==========================================

        private async void Usun_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (sender is not Button button ||
                button.DataContext is not RateType rateType)
                return;

            if (!DialogService.ShowQuestion(
                $"Czy na pewno usunąć typ płatności „{rateType.Name}”?"))
                return;

            try
            {
                await _workplaceService.DeleteRateTypeAsync(rateType.Id);

                DialogService.ShowInfo("Usunięto typ płatności.");

                await LoadRateTypesAsync();
            }
            catch (InvalidOperationException ex)
            {
                DialogService.ShowWarning(ex.Message);
            }
            catch (Exception ex)
            {
                DialogService.ShowError(
                    $"Nie udało się usunąć typu płatności.\n{ex.Message}");
            }
        }

        // ==========================================
        // DODAWANIE NOWEGO TYPU PŁATNOŚCI
        // ==========================================

        private async void DodajNowy_Click(
            object sender,
            RoutedEventArgs e)
        {
            string name = txtNewName.Text.Trim();
            string ColorHex = _selectedColorHex;

            if (string.IsNullOrWhiteSpace(name))
            {
                DialogService.ShowWarning("Podaj nazwę typu płatności.");
                txtNewName.Focus();
                return;
            }

            if (!int.TryParse(txtNewRate.Text, out int rate) || rate <= 0)
            {
                DialogService.ShowWarning(
                    "Podaj poprawną kwotę w pełnych złotych.");
                txtNewRate.Focus();
                return;
            }

            try
            {
                var rateType = new RateType
                {
                    WorkplaceId = _workplace.Id,
                    Name = name,
                    Rate = rate,
                    ColorHex = ColorHex
                };

                await _workplaceService.AddRateTypeAsync(rateType);

                txtNewName.Clear();
                txtNewRate.Clear();

                await LoadRateTypesAsync();

                DialogService.ShowInfo("Dodano nowy typ płatności.");
            }
            catch (Exception ex)
            {
                DialogService.ShowError(
                    $"Nie udało się dodać typu płatności.\n{ex.Message}");
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            AppCloseService.ConfirmCloseApplication();
        }
    }
}

