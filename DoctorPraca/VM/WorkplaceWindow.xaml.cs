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

    }
}
