using System.Collections.Generic;

namespace Lab2CSV.Services
{
    public static class PruebaCatalog
    {
        public const int Resultado = 852;
        public const int ResultadoIrt = 859;
        public const int ResultadoPku = 854;
        public const int Resultado17Oh = 883;
        public const int ResultadoJarabeA1 = 886;
        public const int ResultadoJarabeA2 = 885;
        public const int ResultadoTyr = 888;
        public const int ResultHbF = 889;
        public const int ResultHbA = 890;
        public const int ResultHbS = 891;
        public const int ResultHbC = 892;

        public static IReadOnlySet<int> ValidIds { get; } = new HashSet<int> { 852, 859, 854, 883, 886, 885, 888, 889, 890, 891, 892 };
        public static IReadOnlySet<int> NumericIds { get; } = new HashSet<int> { 852, 854, 859, 883, 886, 885, 888 };
        public static IReadOnlySet<int> AlphaIds { get; } = new HashSet<int> { 889, 890, 891, 892 };
        public static IReadOnlyList<int> HemoglobinIds { get; } = new[] { 889, 890, 891, 892 };

        public static Dictionary<int, string> CreateEmptyResults()
        {
            return new Dictionary<int, string>
            {
                { 852, "#NULL#" }, { 859, "#NULL#" }, { 854, "#NULL#" }, { 883, "#NULL#" },
                { 886, "#NULL#" }, { 885, "#NULL#" }, { 888, "#NULL#" }, { 889, "#NULL#" },
                { 890, "#NULL#" }, { 891, "#NULL#" }, { 892, "#NULL#" }
            };
        }
    }
}
