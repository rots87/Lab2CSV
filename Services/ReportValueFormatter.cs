using System;
using System.Globalization;

namespace Lab2CSV.Services
{
    /// <summary>
    /// Formateo de valores provenientes de Npgsql, preservando el comportamiento
    /// histórico de DatabaseService (incluida la cultura actual en parseo de fechas).
    /// </summary>
    public static class ReportValueFormatter
    {
        public static string FormatNumber(object? dbValue)
        {
            if (dbValue is null || dbValue is DBNull) return "#NULL#";

            switch (dbValue)
            {
                case decimal d:
                    return d.ToString("0.0", CultureInfo.InvariantCulture);
                case byte _:
                case sbyte _:
                case short _:
                case ushort _:
                case int _:
                case uint _:
                case long _:
                case ulong _:
                    break;
            }

            string text = dbValue.ToString() ?? "";
            if (string.IsNullOrEmpty(text)) return "#NULL#";
            if (decimal.TryParse(text, out decimal parsed))
                return parsed.ToString("0.0", CultureInfo.InvariantCulture);
            if (decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out parsed))
                return parsed.ToString("0.0", CultureInfo.InvariantCulture);
            return text;
        }

        public static string? ParseDateOnly(object? dbValue)
        {
            if (dbValue is null || dbValue is DBNull) return null;
            if (DateTime.TryParse(dbValue.ToString(), out DateTime dt))
                return dt.ToString("yyyy-MM-dd");
            return null;
        }

        public static string ParseDateTimeWithTime(object? dbValue)
        {
            if (dbValue is null || dbValue is DBNull) return "#NULL#";
            if (DateTime.TryParse(dbValue.ToString(), out DateTime dt))
                return $"#{dt:yyyy-MM-dd HH:mm:ss}#";
            return "#NULL#";
        }
    }
}
