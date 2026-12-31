using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Lab2CSV.Models;

namespace Lab2CSV.Services
{
    /// <summary>
    /// Genera el CSV del reporte replicando byte a byte el formato histórico
    /// de PreviewForm (headers entre comillas, CRLF, encoding 1252 sin BOM).
    /// </summary>
    public static class CsvReportWriter
    {
        private const string RowSeparator = "\r\n";

        static CsvReportWriter()
        {
            EncodingConfig.EnsureRegistered();
        }

        public static Encoding OutputEncoding { get; } = CreateOutputEncoding();

        private static Encoding CreateOutputEncoding()
        {
            EncodingConfig.EnsureRegistered();
            return Encoding.GetEncoding(1252);
        }

        public static string Build(IEnumerable<Dictionary<string, object>> boletas)
        {
            StringBuilder sb = new StringBuilder();

            List<string> headers = new List<string>();
            foreach (var col in ReportColumns.All)
            {
                headers.Add($"\"{col.Header}\"");
            }
            sb.Append(string.Join(",", headers)).Append(RowSeparator);

            foreach (var boleta in boletas)
            {
                var resultados = (Dictionary<int, string>)boleta["Resultados"];
                List<string> rowValues = new List<string>();

                foreach (var col in ReportColumns.All)
                {
                    string valor = "#NULL#";
                    if (col.TestId.HasValue)
                    {
                        if (resultados.ContainsKey(col.TestId.Value))
                            valor = resultados[col.TestId.Value];
                    }
                    else
                    {
                        string keyFija = col.FixedKey ?? "";
                        if (boleta.ContainsKey(keyFija))
                            valor = boleta[keyFija]?.ToString() ?? "#NULL#";
                    }
                    rowValues.Add(FormatValue(valor));
                }
                sb.Append(string.Join(",", rowValues)).Append(RowSeparator);
            }

            return sb.ToString();
        }

        public static void WriteFile(string filepath, IEnumerable<Dictionary<string, object>> boletas)
        {
            File.WriteAllText(filepath, Build(boletas), OutputEncoding);
        }

        public static string FormatValue(string? valor)
        {
            if (string.IsNullOrEmpty(valor)) return "\"\"";

            // IMPORTANTE: Los valores #NULL# no llevan comillas dobles
            if (valor.StartsWith("#")) return valor;

            return $"\"{valor.Replace("\"", "\"\"")}\"";
        }
    }
}
