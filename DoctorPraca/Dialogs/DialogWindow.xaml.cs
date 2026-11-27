using DoctorPraca.Enums;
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

namespace DoctorPraca.Dialogs
{
    public partial class DialogWindow : Window
    {
        public DialogWindow(
            string title,
            string message,
            DialogType type)
        {
            InitializeComponent();

            TitleText.Text = title;
            MessageText.Text = message;

            ConfigureDialog(type);
        }

        private void ConfigureDialog(DialogType type)
        {
            switch (type)
            {
                case DialogType.Info:
                    SetStyle("i", "#E8F1FF", "#2878D0", "Informacja");
                    break;

                case DialogType.Warning:
                    SetStyle("!", "#FFF5D9", "#C58A16", "Ostrzeżenie");
                    break;

                case DialogType.Error:
                    SetStyle("×", "#FDEBEC", "#D94343", "Błąd");
                    break;

                case DialogType.Question:
                    SetStyle("?", "#E8F5EC", "#269653", "Potwierdzenie");

                    CancelButton.Visibility = Visibility.Visible;
                    OkButton.Content = "Tak";
                    CancelButton.Content = "Nie";
                    break;
            }
        }


        private void SetStyle(
            string icon,
            string background,
            string foreground,
            string title)
        {
            IconText.Text = icon;

            IconBackground.Background =
                new SolidColorBrush((Color)ColorConverter.ConvertFromString(background));

            IconText.Foreground =
                new SolidColorBrush((Color)ColorConverter.ConvertFromString(foreground));

            OkButton.Background =
                new SolidColorBrush((Color)ColorConverter.ConvertFromString(foreground));
        }

        private void OkButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
            Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
