using System;

namespace Lab2CSV.Services
{
    public static class DateRangeValidator
    {
        public const string InvalidRangeMessage = "La fecha desde no puede ser mayor que la fecha hasta.";

        public static bool IsValid(DateTime inicio, DateTime fin) => inicio.Date <= fin.Date;

        public static DateTime GetExclusiveEnd(DateTime fin) => fin.Date.AddDays(1);
    }
}
