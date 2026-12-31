using System;
using Lab2CSV.Services;
using Npgsql;
using Xunit;

namespace Lab2CSV.Tests
{
    public class ConnectionStringProviderTests
    {
        [Fact]
        public void ApplyPassword_WithEncryptedPassword_InjectsPasswordAndPreservesFields()
        {
            string result = ConnectionStringProvider.ApplyPassword(
                "Host=mi-host;Port=5433;Username=usuario;Database=base",
                "cifrado",
                _ => "secreto");

            var builder = new NpgsqlConnectionStringBuilder(result);
            Assert.Equal("mi-host", builder.Host);
            Assert.Equal(5433, builder.Port);
            Assert.Equal("usuario", builder.Username);
            Assert.Equal("base", builder.Database);
            Assert.Equal("secreto", builder.Password);
        }

        [Fact]
        public void ApplyPassword_WithExistingPassword_OverridesWithEncryptedPassword()
        {
            string result = ConnectionStringProvider.ApplyPassword(
                "Host=mi-host;Username=usuario;Database=base;Password=legado",
                "cifrado",
                _ => "secreto");

            var builder = new NpgsqlConnectionStringBuilder(result);
            Assert.Equal("secreto", builder.Password);
            Assert.Equal("mi-host", builder.Host);
        }

        [Fact]
        public void ApplyPassword_WithoutEncryptedPassword_ReturnsLegacyConnectionString()
        {
            const string legacy = "Host=mi-host;Username=usuario;Database=base;Password=legado";

            string result = ConnectionStringProvider.ApplyPassword(legacy, null, _ => "no-debe-usarse");

            Assert.Equal(legacy, result);
        }

        [Fact]
        public void ApplyPassword_InvalidEncryptedPassword_ThrowsClearError()
        {
            var ex = Assert.Throws<InvalidOperationException>(() => ConnectionStringProvider.ApplyPassword(
                "Host=mi-host;Username=usuario;Database=base",
                "no-es-dpapi",
                _ => throw new FormatException("base64 inválido")));

            Assert.Contains("--set-db-password", ex.Message);
        }

        [Fact]
        public void ApplyPassword_WithoutAnyPassword_ThrowsClearError()
        {
            var ex = Assert.Throws<InvalidOperationException>(() => ConnectionStringProvider.ApplyPassword(
                "Host=mi-host;Username=usuario;Database=base",
                null,
                _ => "no-debe-usarse"));

            Assert.Contains("--set-db-password", ex.Message);
        }
    }
}
