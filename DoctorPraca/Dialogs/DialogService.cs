using DoctorPraca.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace DoctorPraca.Dialogs
{
    public static class DialogService
    {
        public static void ShowInfo(string message, string title = "Informacja")
        {
            Show(message, title, DialogType.Info);
        }

        public static void ShowWarning(string message, string title = "Ostrzeżenie")
        {
            Show(message, title, DialogType.Warning);
        }

        public static void ShowError(string message, string title = "Błąd")
        {
            Show(message, title, DialogType.Error);
        }

        public static bool ShowQuestion(string message, string title = "Potwierdzenie")
        {
            return Show(message, title, DialogType.Question);
        }

        private static bool Show(
            string message,
            string title,
            DialogType type)
        {
            var dialog = new DialogWindow(title, message, type);

            if (Application.Current?.MainWindow is Window owner
                && owner.IsVisible)
            {
                dialog.Owner = owner;
            }

            return dialog.ShowDialog() == true;
        }

        public static string? ShowInput(
    string message,
    string defaultValue = "",
    string title = "Podaj wartość")
        {
            var dialog = new InputDialogWindow(
                title,
                message,
                defaultValue);

            if (Application.Current?.MainWindow is Window owner
                && owner.IsVisible)
            {
                dialog.Owner = owner;
            }

            return dialog.ShowDialog() == true
                ? dialog.InputValue
                : null;
        }
    }
}
