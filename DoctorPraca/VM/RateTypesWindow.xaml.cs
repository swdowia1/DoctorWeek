
using DoctorPraca.Dialogs;
using DoctorPraca.Model;
using DoctorPraca.Services;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace DoctorPraca.VM
{
    public partial class RateTypesWindow : Window
    {
        private readonly WorkplaceService _workplaceService;
        private readonly Workplace _workplace;

        private string _selectedColorHex = string.Empty;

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

        // ==========================================
        // WYBÓR KOLORU
        // ==========================================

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
            var rateTypes =
                await _workplaceService.GetRateTypesAsync(_workplace.Id);

            dgRateTypes.ItemsSource = rateTypes;

            UpdateAvailableColors(rateTypes);
        }

        // ==========================================
        // FILTROWANIE DOSTĘPNYCH KOLORÓW
        // ==========================================

        private void UpdateAvailableColors(
            System.Collections.Generic.IEnumerable<RateType> rateTypes)
        {
            var usedColors = rateTypes
                .Select(x => NormalizeColor(x.ColorHex))
                .ToHashSet();

            RadioButton firstAvailable = null;

            foreach (RadioButton radio in spColors.Children
                         .OfType<RadioButton>())
            {
                string color = radio.Tag?.ToString() ?? "";

                bool isUsed = usedColors.Contains(
                    NormalizeColor(color));

                radio.Visibility = isUsed
                    ? Visibility.Collapsed
                    : Visibility.Visible;

                radio.IsChecked = false;

                if (!isUsed && firstAvailable == null)
                {
                    firstAvailable = radio;
                }
            }

            // Automatycznie zaznacz pierwszy wolny kolor
            if (firstAvailable != null)
            {
                firstAvailable.IsChecked = true;
            }
            else
            {
                _selectedColorHex = string.Empty;
            }
        }

        private static string NormalizeColor(string color)
        {
            return (color ?? "").Trim().ToUpperInvariant();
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

            if (string.IsNullOrWhiteSpace(_selectedColorHex))
            {
                DialogService.ShowWarning(
                    "Wszystkie dostępne kolory są już wykorzystane.");

                return;
            }

            try
            {
                var rateType = new RateType
                {
                    WorkplaceId = _workplace.Id,
                    Name = name,
                    Rate = rate,
                    ColorHex = _selectedColorHex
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
