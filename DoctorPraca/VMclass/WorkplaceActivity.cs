using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DoctorPraca.VMclass
{
    public class WorkplaceActivity
    {
        public bool HasWorkToday { get; set; }
        public decimal TodayCount { get; set; }
        public decimal WeekCount { get; set; }

        public decimal MonthCount { get; set; }

        public string TodayText =>
            HasWorkToday ? $"Dzisiaj zarejestrowano {TodayCount}" : "Brak zadań na dzisiaj";
        public string WeekText => $"W tym tygodniu: {WeekCount}";

        public string MonthText => $"W tym miesiącu: {MonthCount}";

    }
}
