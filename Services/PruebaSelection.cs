using System.Collections.Generic;

namespace Lab2CSV.Services
{
    public readonly record struct PruebaRowDecision(
        int PruebaOrdenId,
        int PruebaId,
        string NombrePrueba,
        bool EsValida);

    public readonly record struct BoletaStatusDecision(bool Aceptada, string? NombrePruebaRechazo)
    {
        public string StdoBoleta => Aceptada ? "A" : "R";

        public string? PacienteOverride => Aceptada ? null : NombrePruebaRechazo;
    }

    /// <summary>
    /// Resuelve el estado final de una boleta a partir de todas sus filas de prueba,
    /// sin depender del orden en que hayan llegado de la base de datos.
    /// </summary>
    public static class PruebaSelection
    {
        public static BoletaStatusDecision Resolver(IEnumerable<PruebaRowDecision> filas)
        {
            bool hayValida = false;
            PruebaRowDecision? mejorRechazo = null;

            foreach (var fila in filas)
            {
                if (fila.EsValida)
                {
                    hayValida = true;
                    continue;
                }

                if (mejorRechazo is null || EsPrioridad(fila, mejorRechazo.Value))
                    mejorRechazo = fila;
            }

            if (hayValida)
                return new BoletaStatusDecision(true, null);

            return mejorRechazo is { } rechazo
                ? new BoletaStatusDecision(false, rechazo.NombrePrueba)
                : new BoletaStatusDecision(false, null);
        }

        private static bool EsPrioridad(PruebaRowDecision candidata, PruebaRowDecision actual)
        {
            if (candidata.PruebaOrdenId != actual.PruebaOrdenId)
                return candidata.PruebaOrdenId < actual.PruebaOrdenId;

            return candidata.PruebaId < actual.PruebaId;
        }
    }
}
