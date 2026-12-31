using System;
using Lab2CSV.Services;
using Xunit;

namespace Lab2CSV.Tests
{
    public class CliArgsTests
    {
        [Fact]
        public void IsSetDbPassword_FindsFlag_CaseInsensitive()
        {
            Assert.True(CliArgs.IsSetDbPassword(new[] { CliArgs.SetDbPasswordFlag }));
            Assert.True(CliArgs.IsSetDbPassword(new[] { "--Set-Db-Password" }));
            Assert.True(CliArgs.IsSetDbPassword(new[] { "otro", "--SET-DB-PASSWORD", "mas" }));
        }

        [Fact]
        public void IsSetDbPassword_DoesNotMatchOtherArgsOrPrefixedFlag()
        {
            Assert.False(CliArgs.IsSetDbPassword(Array.Empty<string>()));
            Assert.False(CliArgs.IsSetDbPassword(new[] { "--set-db-password=x" }));
            Assert.False(CliArgs.IsSetDbPassword(new[] { "--set-db-password2" }));
            Assert.False(CliArgs.IsSetDbPassword(new[] { "set-db-password" }));
        }
    }
}
