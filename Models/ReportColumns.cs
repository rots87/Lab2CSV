using System.Collections.Generic;

namespace Lab2CSV.Models
{
    /// <summary>
    /// Catálogo ordenado de columnas del reporte CSV.
    /// </summary>
    public static class ReportColumns
    {
        public static IReadOnlyList<ReportColumn> All { get; } = new List<ReportColumn>
        {
            ReportColumn.Fixed("codigoE", "codigoE"),
            ReportColumn.Fixed("Boleta", "Boleta"),
            ReportColumn.Fixed("FechaTomaMx", "FechaTomaMx"),
            ReportColumn.Fixed("Paciente", "Paciente"),
            ReportColumn.Fixed("Edad", "Edad"),
            ReportColumn.Fixed("Sexo", "Sexo"),
            ReportColumn.Fixed("Expediente", "Expediente"),
            ReportColumn.Fixed("Recepcion", "Recepcion"),
            ReportColumn.Fixed("Procesamiento", "Procesamiento"),
            ReportColumn.Fixed("FResultado", "FResultado"),
            ReportColumn.Result("Resultado", 852),
            ReportColumn.Fixed("FechaRechazo", "FechaRechazo"),
            ReportColumn.Fixed("EstadoPaciente", "EstadoPaciente"),
            ReportColumn.Fixed("StdoBoleta", "StdoBoleta"),
            ReportColumn.Fixed("Update", "Update"),
            ReportColumn.Fixed("ReferidoPor", "ReferidoPor"),
            ReportColumn.Fixed("Id", "Id"),
            ReportColumn.Result("ResultadoIRT", 859),
            ReportColumn.Result("ResultadoPKU", 854),
            ReportColumn.Result("Resultado17OH", 883),
            ReportColumn.Result("ResultadoJarabeA1", 886),
            ReportColumn.Result("ResultadoJarabeA2", 885),
            ReportColumn.Result("ResultadoTyr", 888),
            ReportColumn.Result("ResultHbF", 889),
            ReportColumn.Result("ResultHbA", 890),
            ReportColumn.Result("ResultHbS", 891),
            ReportColumn.Result("ResultHbC", 892)
        };
    }
}
