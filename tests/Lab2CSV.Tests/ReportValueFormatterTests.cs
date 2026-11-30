using System;
using Lab2CSV.Services;
using Xunit;

namespace Lab2CSV.Tests
{
    public class ReportValueFormatterTests
    {
        [Fact]
        public void FormatNumber_UsesOneInvariantDecimal()
        {
            Assert.Equal("1.5", ReportValueFormatter.FormatNumber(1.5m));
            Assert.Equal("2.0", ReportValueFormatter.FormatNumber(2));
            Assert.Equal("-2.3", ReportValueFormatter.FormatNumber(-2.26m));
        }

        [Fact]
        public void FormatNumber_ReturnsNullTokenForEmptyValues()
        {
            Assert.Equal("#NULL#", ReportValueFormatter.FormatNumber(null));
            Assert.Equal("#NULL#", ReportValueFormatter.FormatNumber(DBNull.Value));
            Assert.Equal("#NULL#", ReportValueFormatter.FormatNumber(""));
        }

        [Fact]
        public void FormatNumber_ReturnsOriginalTextWhenNotNumeric()
        {
            Assert.Equal("abc", ReportValueFormatter.FormatNumber("abc"));
        }

        [Fact]
        public void ParseDateOnly_FormatsOnlyTheDate()
        {
            Assert.Equal("2026-01-02", ReportValueFormatter.ParseDateOnly("2026-01-02 10:20:30"));
            Assert.Null(ReportValueFormatter.ParseDateOnly(null));
        }

        [Fact]
        public void ParseDateTimeWithTime_WrapsTimestampInHashes()
        {
            Assert.Equal("#2026-01-02 10:20:30#", ReportValueFormatter.ParseDateTimeWithTime("2026-01-02 10:20:30"));
            Assert.Equal("#NULL#", ReportValueFormatter.ParseDateTimeWithTime("no-es-fecha"));
        }
    }
}
