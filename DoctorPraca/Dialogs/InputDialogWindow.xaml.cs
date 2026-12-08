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
    public partial class InputDialogWindow : Window
    {
        public string InputValue { get; private set; } = "";

        public InputDialogWindow(
            string title,
            string message,
            string defaultValue = "")
        {
            InitializeComponent();

            Title = title;
            MessageText.Text = message;
            InputTextBox.Text = defaultValue;

            Loaded += (_, _) =>
            {
                InputTextBox.Focus();
                InputTextBox.SelectAll();
            };
        }

        private void Confirm_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(InputTextBox.Text))
            {
                InputTextBox.Focus();
                return;
            }

            InputValue = InputTextBox.Text.Trim();

            DialogResult = true;
        }
    }
}
