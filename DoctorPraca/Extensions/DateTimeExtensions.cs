using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DoctorPraca.Extensions
{
    public static class DateTimeExtensions
    {
        public static string ToPolishDate(this DateTime date)
        {
            return date.ToString(
                "d MMMM dddd yyyy",
                new System.Globalization.CultureInfo("pl-PL"));
        }
    }
}
