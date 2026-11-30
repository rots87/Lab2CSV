using System.Collections.Generic;
using Lab2CSV.Services;
using Xunit;

namespace Lab2CSV.Tests
{
    public class BoletaRulesTests
    {
        private static Dictionary<string, object> CreateBoleta(Dictionary<int, string> resultados)
        {
            return new Dictionary<string, object>
            {
                ["Resultados"] = resultados,
                ["StdoBoleta"] = "R",
                ["Procesamiento"] = "#NULL#",
                ["FechaRechazo"] = "#2026-01-01#"
            };
        }

        [Fact]
        public void ReordenarHemoglobinas_MovesLettersToFixedColumns()
        {
            var resultados = PruebaCatalog.CreateEmptyResults();
            resultados[889] = "A";
            resultados[890] = "F";
            resultados[891] = "C";
            resultados[892] = "S";
            var boleta = CreateBoleta(resultados);

            BoletaRules.ReordenarHemoglobinas(new[] { boleta });

            Assert.Equal("F", resultados[889]);
            Assert.Equal("A", resultados[890]);
            Assert.Equal("S", resultados[891]);
            Assert.Equal("C", resultados[892]);
        }

        [Fact]
        public void ReordenarHemoglobinas_DropsInvalidValues()
        {
            var resultados = PruebaCatalog.CreateEmptyResults();
            resultados[889] = "ZZ";
            var boleta = CreateBoleta(resultados);

            BoletaRules.ReordenarHemoglobinas(new[] { boleta });

            Assert.All(resultados.Values, v => Assert.Equal("#NULL#", v));
        }

        [Fact]
        public void ApplyFinalStatus_ConvertsRejectedWithProcessingToAccepted()
        {
            var boleta = CreateBoleta(PruebaCatalog.CreateEmptyResults());
            boleta["Procesamiento"] = "#2026-01-03 10:20:30#";

            BoletaRules.ApplyFinalStatus(new[] { boleta });

            Assert.Equal("A", boleta["StdoBoleta"]);
            Assert.Equal("#NULL#", boleta["FechaRechazo"]);
        }

        [Fact]
        public void ApplyFinalStatus_KeepsRejectedWithoutProcessing()
        {
            var boleta = CreateBoleta(PruebaCatalog.CreateEmptyResults());

            BoletaRules.ApplyFinalStatus(new[] { boleta });

            Assert.Equal("R", boleta["StdoBoleta"]);
            Assert.Equal("#2026-01-01#", boleta["FechaRechazo"]);
        }
    }
}
