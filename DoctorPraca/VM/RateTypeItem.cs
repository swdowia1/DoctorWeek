using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DoctorPraca.VM
{
    public class RateTypeItem
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public int Rate { get; set; }

        public string RateDisplay { get; set; } = string.Empty;

        public bool IsCustom { get; set; }

        public string Description { get; set; } = string.Empty;



        public string SelectedTimeLabel { get; set; } = "1 h";

        public List<TimeOption> TimeOptions { get; set; } = new();
    }

}
