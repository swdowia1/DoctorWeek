using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace DoctorPraca.Dialogs
{
    public static class AppCloseService
    {
        public static void ConfirmCloseApplication()
        {
            bool result = DialogService.ShowQuestion(
                "Czy na pewno chcesz zamknąć całą aplikację?",
                "Zamykanie aplikacji");

            if (result)
            {
                Application.Current.Shutdown();
            }
        }
    }
}
