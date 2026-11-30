using Lab2CSV.Services;
using Xunit;

namespace Lab2CSV.Tests
{
    public class PruebaCatalogTests
    {
        [Fact]
        public void Catalog_HasExpectedIds()
        {
            Assert.Equal(11, PruebaCatalog.ValidIds.Count);
            Assert.Equal(7, PruebaCatalog.NumericIds.Count);
            Assert.Equal(4, PruebaCatalog.AlphaIds.Count);
            Assert.Equal(new[] { 889, 890, 891, 892 }, PruebaCatalog.HemoglobinIds);
        }

        [Fact]
        public void CreateEmptyResults_CreatesAllNullSlots()
        {
            var results = PruebaCatalog.CreateEmptyResults();

            Assert.Equal(11, results.Count);
            Assert.All(results.Values, v => Assert.Equal("#NULL#", v));
        }
    }
}
