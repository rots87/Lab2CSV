using System;
using System.Collections.Generic;

namespace Lab2CSV.Services
{
    public static class BoletaRules
    {
        /// <summary>
        /// Reordena los valores de hemoglobinas (F, A, S, C) a sus columnas correctas
        /// sin importar en qué ID de prueba (889-892) fueron almacenados originalmente.
        /// </summary>
        public static void ReordenarHemoglobinas(IEnumerable<Dictionary<string, object>> boletas)
        {
            foreach (var boleta in boletas)
            {
                var resultados = (Dictionary<int, string>)boleta["Resultados"];
                var hemoglobinaEncontrada = new Dictionary<string, string>();

                foreach (int idHb in PruebaCatalog.AlphaIds)
                {
                    if (resultados.TryGetValue(idHb, out var valorHb) && valorHb is not null && valorHb != "#NULL#")
                    {
                        string valor = valorHb.Trim().ToUpper();
                        if (valor == "F" || valor == "A" || valor == "S" || valor == "C")
                            hemoglobinaEncontrada[valor] = valor;
                    }
                }

                resultados[PruebaCatalog.ResultHbF] = "#NULL#";
                resultados[PruebaCatalog.ResultHbA] = "#NULL#";
                resultados[PruebaCatalog.ResultHbS] = "#NULL#";
                resultados[PruebaCatalog.ResultHbC] = "#NULL#";

                if (hemoglobinaEncontrada.ContainsKey("F")) resultados[PruebaCatalog.ResultHbF] = "F";
                if (hemoglobinaEncontrada.ContainsKey("A")) resultados[PruebaCatalog.ResultHbA] = "A";
                if (hemoglobinaEncontrada.ContainsKey("S")) resultados[PruebaCatalog.ResultHbS] = "S";
                if (hemoglobinaEncontrada.ContainsKey("C")) resultados[PruebaCatalog.ResultHbC] = "C";
            }
        }

        public static void ApplyFinalStatus(IEnumerable<Dictionary<string, object>> boletas)
        {
            foreach (var boleta in boletas)
            {
                if (boleta["StdoBoleta"].ToString() == "R" && boleta["Procesamiento"].ToString() != "#NULL#")
                {
                    boleta["StdoBoleta"] = "A";
                    boleta["FechaRechazo"] = "#NULL#";
                }
            }
        }
    }
}
