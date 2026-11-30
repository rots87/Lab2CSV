namespace Lab2CSV.Models
{
    /// <summary>
    /// Describe una columna del reporte. Si <see cref="TestId"/> tiene valor,
    /// el dato sale del diccionario de resultados; si no, de la clave fija de la boleta.
    /// </summary>
    public sealed class ReportColumn
    {
        public string Header { get; }
        public string? FixedKey { get; }
        public int? TestId { get; }

        public ReportColumn(string header, string? fixedKey = null, int? testId = null)
        {
            Header = header;
            FixedKey = fixedKey;
            TestId = testId;
        }

        public static ReportColumn Fixed(string header, string key) => new(header, key);
        public static ReportColumn Result(string header, int testId) => new(header, null, testId);
    }
}
