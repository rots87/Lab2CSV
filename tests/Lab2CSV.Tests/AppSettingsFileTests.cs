using System;
using System.IO;
using System.Text.Json;
using Lab2CSV.Services;
using Xunit;

namespace Lab2CSV.Tests
{
    public class AppSettingsFileTests
    {
        private static string CreateTempPath()
        {
            return Path.Combine(AppContext.BaseDirectory, $"appsettings-test-{Guid.NewGuid():N}.json");
        }

        [Fact]
        public void SetDatabasePassword_NewFile_CreatesDatabasePasswordEncrypted()
        {
            string path = CreateTempPath();
            try
            {
                AppSettingsFile.SetDatabasePassword(path, "cifrado");

                Assert.True(File.Exists(path));
                using var document = JsonDocument.Parse(File.ReadAllText(path));
                Assert.Equal("cifrado", document.RootElement.GetProperty("Database").GetProperty("PasswordEncrypted").GetString());
            }
            finally
            {
                if (File.Exists(path)) File.Delete(path);
            }
        }

        [Fact]
        public void SetDatabasePassword_ExistingFile_PreservesOtherKeys()
        {
            string path = CreateTempPath();
            try
            {
                File.WriteAllText(path,
                    "{\"Database\":{\"ConnectionString\":\"Host=h;Username=u;Database=d\"},\"Otra\":{\"Valor\":42}}");

                AppSettingsFile.SetDatabasePassword(path, "nuevo");

                using var document = JsonDocument.Parse(File.ReadAllText(path));
                var root = document.RootElement;
                Assert.Equal("Host=h;Username=u;Database=d",
                    root.GetProperty("Database").GetProperty("ConnectionString").GetString());
                Assert.Equal("nuevo", root.GetProperty("Database").GetProperty("PasswordEncrypted").GetString());
                Assert.Equal(42, root.GetProperty("Otra").GetProperty("Valor").GetInt32());
            }
            finally
            {
                if (File.Exists(path)) File.Delete(path);
            }
        }

        [Fact]
        public void SetDatabasePassword_JsonWithCommentsAndTrailingCommas_UpdatesAndPreservesKeys()
        {
            string path = CreateTempPath();
            try
            {
                File.WriteAllText(path,
                    "{\n  // comentario\n  \"Database\": { \"ConnectionString\": \"Host=h\", },\n  \"Otra\": 42,\n}");

                AppSettingsFile.SetDatabasePassword(path, "cifrado");

                using var document = JsonDocument.Parse(File.ReadAllText(path));
                var root = document.RootElement;
                Assert.Equal("Host=h", root.GetProperty("Database").GetProperty("ConnectionString").GetString());
                Assert.Equal("cifrado", root.GetProperty("Database").GetProperty("PasswordEncrypted").GetString());
                Assert.Equal(42, root.GetProperty("Otra").GetInt32());
            }
            finally
            {
                if (File.Exists(path)) File.Delete(path);
            }
        }

        [Fact]
        public void SetDatabasePassword_DatabaseNotObject_ThrowsClearErrorAndKeepsFile()
        {
            string path = CreateTempPath();
            try
            {
                const string original = "{\"Database\":\"x\",\"Otra\":1}";
                File.WriteAllText(path, original);

                var ex = Assert.Throws<InvalidOperationException>(
                    () => AppSettingsFile.SetDatabasePassword(path, "x"));

                Assert.Contains("Database", ex.Message);
                Assert.Contains(path, ex.Message);
                Assert.Equal(original, File.ReadAllText(path));
            }
            finally
            {
                if (File.Exists(path)) File.Delete(path);
            }
        }

        [Fact]
        public void SetDatabasePassword_DuplicateDatabaseSection_ThrowsClearErrorAndKeepsFile()
        {
            string path = CreateTempPath();
            try
            {
                const string original = "{\"Database\":{\"A\":1},\"Database\":{\"B\":2}}";
                File.WriteAllText(path, original);

                var ex = Assert.Throws<InvalidOperationException>(
                    () => AppSettingsFile.SetDatabasePassword(path, "x"));

                Assert.Contains("duplicadas", ex.Message);
                Assert.Contains(path, ex.Message);
                Assert.Equal(original, File.ReadAllText(path));
            }
            finally
            {
                if (File.Exists(path)) File.Delete(path);
            }
        }

        [Fact]
        public void SetDatabasePassword_InvalidJson_ThrowsClearError()
        {
            string path = CreateTempPath();
            try
            {
                File.WriteAllText(path, "{ no es json");

                var ex = Assert.Throws<InvalidOperationException>(
                    () => AppSettingsFile.SetDatabasePassword(path, "x"));

                Assert.Contains("JSON", ex.Message);
                Assert.Contains(path, ex.Message);
            }
            finally
            {
                if (File.Exists(path)) File.Delete(path);
            }
        }
    }
}
