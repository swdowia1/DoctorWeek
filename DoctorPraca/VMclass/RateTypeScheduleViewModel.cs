using DoctorPraca.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DoctorPraca.VMclass
{
    public class RateTypeScheduleViewModel
    {
        public RateType RateType { get; set; } = null!;

        public string Monday { get; set; } = "";
        public string Tuesday { get; set; } = "";
        public string Wednesday { get; set; } = "";
        public string Thursday { get; set; } = "";
        public string Friday { get; set; } = "";
        public string Saturday { get; set; } = "";
        public string Sunday { get; set; } = "";
    }
}
