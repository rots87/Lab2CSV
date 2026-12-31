using Lab2CSV.Services;
using Xunit;

namespace Lab2CSV.Tests
{
    public class PruebaSelectionTests
    {
        [Fact]
        public void Resolver_UnaValidaYUnaRechazada_AceptaSinImportarOrden()
        {
            var valida = new PruebaRowDecision(10, 854, "PKU", true);
            var rechazada = new PruebaRowDecision(20, 999, "Rechazada Mx Insuficiente", false);

            var conRechazadaPrimero = PruebaSelection.Resolver(new[] { rechazada, valida });
            var conValidaPrimero = PruebaSelection.Resolver(new[] { valida, rechazada });

            Assert.True(conRechazadaPrimero.Aceptada);
            Assert.Equal("A", conRechazadaPrimero.StdoBoleta);
            Assert.Null(conRechazadaPrimero.PacienteOverride);
            Assert.Equal(conRechazadaPrimero, conValidaPrimero);
        }

        [Fact]
        public void Resolver_DosRechazadas_GanaMenorPruebaOrdenId()
        {
            var primera = new PruebaRowDecision(10, 500, "Rechazada Mx Insuficiente", false);
            var segunda = new PruebaRowDecision(20, 400, "Rechazada Mx Sobresaturada", false);

            var normal = PruebaSelection.Resolver(new[] { primera, segunda });
            var invertido = PruebaSelection.Resolver(new[] { segunda, primera });

            Assert.False(normal.Aceptada);
            Assert.Equal("R", normal.StdoBoleta);
            Assert.Equal("Rechazada Mx Insuficiente", normal.PacienteOverride);
            Assert.Equal(normal, invertido);
        }

        [Fact]
        public void Resolver_EmpatePruebaOrdenId_GanaMenorPruebaId()
        {
            var menorPruebaId = new PruebaRowDecision(10, 500, "Rechazada Mx Insuficiente", false);
            var mayorPruebaId = new PruebaRowDecision(10, 600, "Rechazada Mx Sobresaturada", false);

            var normal = PruebaSelection.Resolver(new[] { menorPruebaId, mayorPruebaId });
            var invertido = PruebaSelection.Resolver(new[] { mayorPruebaId, menorPruebaId });

            Assert.Equal("Rechazada Mx Insuficiente", normal.PacienteOverride);
            Assert.Equal(normal, invertido);
        }

        [Fact]
        public void Resolver_SoloUnaRechazada_DevuelveRSuNombre()
        {
            var rechazada = new PruebaRowDecision(15, 777, "Rechazada Mx Fuera de Tiempo", false);

            var resultado = PruebaSelection.Resolver(new[] { rechazada });

            Assert.False(resultado.Aceptada);
            Assert.Equal("R", resultado.StdoBoleta);
            Assert.Equal("Rechazada Mx Fuera de Tiempo", resultado.PacienteOverride);
        }
    }
}
