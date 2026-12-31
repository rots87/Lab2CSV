using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Lab2CSV.Models;
using Lab2CSV.Services;
using Xunit;

namespace Lab2CSV.Tests
{
    public class CsvParityTests
    {
        private sealed class LegacyColumn
        {
            public string Header { get; }
            public string? KeyFija { get; }
            public int? IdPrueba { get; }

            public LegacyColumn(string header, string? keyFija, int? idPrueba)
            {
                Header = header;
                KeyFija = keyFija;
                IdPrueba = idPrueba;
            }
        }

        private static readonly LegacyColumn[] LegacyColumns =
        {
            new("codigoE", "codigoE", null),
            new("Boleta", "Boleta", null),
            new("FechaTomaMx", "FechaTomaMx", null),
            new("Paciente", "Paciente", null),
            new("Edad", "Edad", null),
            new("Sexo", "Sexo", null),
            new("Expediente", "Expediente", null),
            new("Recepcion", "Recepcion", null),
            new("Procesamiento", "Procesamiento", null),
            new("FResultado", "FResultado", null),
            new("Resultado", null, 852),
            new("FechaRechazo", "FechaRechazo", null),
            new("EstadoPaciente", "EstadoPaciente", null),
            new("StdoBoleta", "StdoBoleta", null),
            new("Update", "Update", null),
            new("ReferidoPor", "ReferidoPor", null),
            new("Id", "Id", null),
            new("ResultadoIRT", null, 859),
            new("ResultadoPKU", null, 854),
            new("Resultado17OH", null, 883),
            new("ResultadoJarabeA1", null, 886),
            new("ResultadoJarabeA2", null, 885),
            new("ResultadoTyr", null, 888),
            new("ResultHbF", null, 889),
            new("ResultHbA", null, 890),
            new("ResultHbS", null, 891),
            new("ResultHbC", null, 892)
        };

        [Fact]
        public void Header_IsByteIdenticalToLegacy()
        {
            var data = new Dictionary<string, Dictionary<string, object>>();

            string actual = CsvReportWriter.Build(data.Values);
            string expected = BuildLegacyCsv(data);

            Assert.Equal(expected, actual);
            Assert.Equal(27, LegacyColumns.Length);
            Assert.Equal(27, ReportColumns.All.Count);
        }

        [Fact]
        public void FormatValue_MatchesLegacyRules()
        {
            Assert.Equal("#NULL#", CsvReportWriter.FormatValue("#NULL#"));
            Assert.Equal("\"\"", CsvReportWriter.FormatValue(""));
            Assert.Equal("\"\"", CsvReportWriter.FormatValue(null));
            Assert.Equal("\"A,B\"", CsvReportWriter.FormatValue("A,B"));
            Assert.Equal("\"dijo \"\"hola\"\"\"", CsvReportWriter.FormatValue("dijo \"hola\""));
            Assert.Equal("#2026-01-01#", CsvReportWriter.FormatValue("#2026-01-01#"));
        }

        [Fact]
        public void Build_MatchesLegacy_OnEdgeCaseRows()
        {
            var data = CreateEdgeCaseData();

            Assert.Equal(BuildLegacyCsv(data), CsvReportWriter.Build(data.Values));
        }

        [Fact]
        public void Build_MatchesLegacy_OnDeterministicFuzz()
        {
            var random = new Random(20261130);

            for (int iteration = 0; iteration < 200; iteration++)
            {
                var data = CreateFuzzData(random, 50);
                Assert.Equal(BuildLegacyCsv(data), CsvReportWriter.Build(data.Values));
            }
        }

        [Fact]
        public void Build_UsesOnlyCrLf_NoIsolatedLf()
        {
            var data = CreateEdgeCaseData();

            string csv = CsvReportWriter.Build(data.Values);

            Assert.Contains("\r\n", csv);
            Assert.DoesNotContain("\n", csv.Replace("\r\n", string.Empty));
            Assert.EndsWith("\r\n", csv);
        }

        [Fact]
        public void WriteFile_MatchesLegacyBytes_AndHasNoBom()
        {
            EncodingConfig.EnsureRegistered();
            var data = CreateEdgeCaseData();

            string expectedText = BuildLegacyCsv(data);
            byte[] expectedBytes = Encoding.GetEncoding(1252).GetBytes(expectedText);

            string path = Path.Combine(Path.GetTempPath(), $"lab2csv-parity-{Guid.NewGuid():N}.csv");
            try
            {
                CsvReportWriter.WriteFile(path, data.Values);
                byte[] actualBytes = File.ReadAllBytes(path);

                Assert.Equal(expectedBytes, actualBytes);
                Assert.False(actualBytes.Length >= 3 &&
                             actualBytes[0] == 0xEF &&
                             actualBytes[1] == 0xBB &&
                             actualBytes[2] == 0xBF);
                Assert.Contains((byte)0xF1, actualBytes);
            }
            finally
            {
                if (File.Exists(path)) File.Delete(path);
            }
        }

        private static Dictionary<string, Dictionary<string, object>> CreateEdgeCaseData()
        {
            var data = new Dictionary<string, Dictionary<string, object>>
            {
                ["1001"] = CreateBoleta("1001", new Dictionary<int, string>
                {
                    [852] = "1.5",
                    [859] = "2.0",
                    [854] = "#NULL#",
                    [883] = "",
                    [886] = "A,B",
                    [885] = "dijo \"hola\"",
                    [888] = "#2026-01-01#",
                    [889] = "F",
                    [890] = "A",
                    [891] = "S",
                    [892] = "C"
                }, paciente: "JOSÉ ñandú", update: "X", stdo: "A"),
                ["1002"] = CreateBoleta("1002", new Dictionary<int, string>(), paciente: "", update: "", stdo: "R")
            };

            return data;
        }

        private static Dictionary<string, object> CreateBoleta(
            string boleta,
            Dictionary<int, string> resultados,
            string paciente = "PACIENTE",
            string update = "#NULL#",
            string stdo = "R")
        {
            return new Dictionary<string, object>
            {
                ["codigoE"] = "BLOOM-1",
                ["Boleta"] = boleta,
                ["FechaTomaMx"] = "#2026-01-01#",
                ["Paciente"] = paciente,
                ["Edad"] = 30,
                ["Sexo"] = "M",
                ["Expediente"] = "CI-123",
                ["Recepcion"] = "#2026-01-02#",
                ["Procesamiento"] = "#2026-01-03 10:20:30#",
                ["FResultado"] = "#2026-01-03 10:20:30#",
                ["FechaRechazo"] = "#NULL#",
                ["EstadoPaciente"] = "#NULL#",
                ["StdoBoleta"] = stdo,
                ["Update"] = update,
                ["ReferidoPor"] = "#NULL#",
                ["Id"] = "DTIC-1",
                ["Resultados"] = resultados
            };
        }

        private static Dictionary<string, Dictionary<string, object>> CreateFuzzData(Random random, int rows)
        {
            string[] corpus =
            {
                "", "#NULL#", "#2026-01-01#", "A,B", "dijo \"hola\"", "ñandú",
                "100%", "line\nbreak", "  spaces  ", "\t", ";", "#", "#hola",
                "\"", "0", "1.5", "-2.25", "F", "A", "S", "C", "ZZ"
            };

            var data = new Dictionary<string, Dictionary<string, object>>();

            for (int i = 0; i < rows; i++)
            {
                var resultados = new Dictionary<int, string>();
                foreach (int id in new[] { 852, 859, 854, 883, 886, 885, 888, 889, 890, 891, 892 })
                {
                    if (random.Next(4) != 0)
                        resultados[id] = corpus[random.Next(corpus.Length)];
                }

                data[(1000 + i).ToString()] = CreateBoleta(
                    (1000 + i).ToString(),
                    resultados,
                    paciente: corpus[random.Next(corpus.Length)],
                    update: corpus[random.Next(corpus.Length)],
                    stdo: random.Next(2) == 0 ? "A" : "R");
            }

            return data;
        }

        // Copia literal del comportamiento legacy de PreviewForm.GenerarArchivoCSV / FormatearValorCSV.
        private static string BuildLegacyCsv(Dictionary<string, Dictionary<string, object>> data)
        {
            StringBuilder sb = new StringBuilder();

            List<string> headers = new List<string>();
            foreach (var col in LegacyColumns)
            {
                headers.Add($"\"{col.Header}\"");
            }
            sb.AppendLine(string.Join(",", headers));

            foreach (var key in data.Keys)
            {
                var boleta = data[key];
                var resultados = (Dictionary<int, string>)boleta["Resultados"];
                List<string> rowValues = new List<string>();

                foreach (var col in LegacyColumns)
                {
                    string valor = "#NULL#";
                    if (col.IdPrueba.HasValue)
                    {
                        if (resultados.ContainsKey(col.IdPrueba.Value))
                            valor = resultados[col.IdPrueba.Value];
                    }
                    else
                    {
                        if (col.KeyFija is not null && boleta.ContainsKey(col.KeyFija))
                            valor = boleta[col.KeyFija]?.ToString() ?? "#NULL#";
                    }
                    rowValues.Add(FormatearValorCSV(valor));
                }
                sb.AppendLine(string.Join(",", rowValues));
            }

            return sb.ToString();
        }

        private static string FormatearValorCSV(string valor)
        {
            if (string.IsNullOrEmpty(valor)) return "\"\"";
            if (valor.StartsWith("#")) return valor;
            return $"\"{valor.Replace("\"", "\"\"")}\"";
        }
    }
}
