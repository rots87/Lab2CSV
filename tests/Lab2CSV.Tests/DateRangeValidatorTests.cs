using System;
using Lab2CSV.Services;
using Xunit;

namespace Lab2CSV.Tests
{
    public class DateRangeValidatorTests
    {
        [Fact]
        public void SameDay_IsValid()
        {
            Assert.True(DateRangeValidator.IsValid(
                new DateTime(2026, 1, 1),
                new DateTime(2026, 1, 1, 23, 59, 59)));
        }

        [Fact]
        public void InvertedRange_IsInvalid()
        {
            Assert.False(DateRangeValidator.IsValid(
                new DateTime(2026, 1, 2),
                new DateTime(2026, 1, 1)));
        }

        [Fact]
        public void GetExclusiveEnd_AddsOneDayAndDropsTime()
        {
            Assert.Equal(
                new DateTime(2026, 1, 2),
                DateRangeValidator.GetExclusiveEnd(new DateTime(2026, 1, 1, 23, 59, 59)));
        }

        [Fact]
        public void InvalidRangeMessage_IsNotEmpty()
        {
            Assert.False(string.IsNullOrWhiteSpace(DateRangeValidator.InvalidRangeMessage));
        }
    }
}
