using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text.Json;
using Npgsql;

namespace Lab2CSV.Services
{
    public static class ConnectionStringProvider
    {
        public const string EnvironmentVariableName = "LAB2CSV_DB_CONNECTION";
        private const string SettingsFileName = "appsettings.json";

        public static string GetConnectionString()
        {
            string? fromEnvironment = Environment.GetEnvironmentVariable(EnvironmentVariableName);
            if (!string.IsNullOrWhiteSpace(fromEnvironment)) return fromEnvironment;

            foreach (string path in EnumerateCandidatePaths())
            {
                if (!File.Exists(path)) continue;
                string? connectionString = ReadFromJson(path, out string? passwordEncrypted);
                if (string.IsNullOrWhiteSpace(connectionString)) continue;

                return ApplyPassword(connectionString, passwordEncrypted, DpapiPasswordProtector.Decrypt);
            }

            throw new InvalidOperationException(
                $"No se encontró la cadena de conexión. Defina {EnvironmentVariableName} o cree {SettingsFileName} " +
                "junto al ejecutable con la clave Database:ConnectionString. Use appsettings.Example.json como plantilla.");
        }

        internal static string ApplyPassword(
            string connectionString,
            string? passwordEncrypted,
            Func<string, string> decryptor)
        {
            var builder = new NpgsqlConnectionStringBuilder(connectionString);

            if (!string.IsNullOrWhiteSpace(passwordEncrypted))
            {
                string password;
                try
                {
                    password = decryptor(passwordEncrypted);
                }
                catch (Exception ex) when (ex is FormatException or CryptographicException)
                {
                    throw new InvalidOperationException(
                        "Database:PasswordEncrypted no es un valor DPAPI válido. " +
                        "Ejecute \"Lab2CSV.exe --set-db-password\" para generarlo nuevamente.", ex);
                }

                builder.Password = password;
                return builder.ConnectionString;
            }

            if (string.IsNullOrEmpty(builder.Password))
                throw new InvalidOperationException(
                    "La cadena de conexión no contiene contraseña. Ejecute \"Lab2CSV.exe --set-db-password\" " +
                    "para guardar Database:PasswordEncrypted en appsettings.json o incluya Password= en la cadena.");

            return connectionString;
        }

        private static IEnumerable<string> EnumerateCandidatePaths()
        {
            string baseDirectory = Path.Combine(AppContext.BaseDirectory, SettingsFileName);
            yield return baseDirectory;

            string currentDirectory = Path.Combine(Directory.GetCurrentDirectory(), SettingsFileName);
            if (!string.Equals(currentDirectory, baseDirectory, StringComparison.OrdinalIgnoreCase))
                yield return currentDirectory;
        }

        private static string? ReadFromJson(string path, out string? passwordEncrypted)
        {
            passwordEncrypted = null;
            try
            {
                using var document = JsonDocument.Parse(File.ReadAllText(path));
                var root = document.RootElement;
                string? connectionString = null;

                if (root.TryGetProperty("Database", out var database))
                {
                    if (database.TryGetProperty("ConnectionString", out var databaseConnectionString))
                        connectionString = databaseConnectionString.GetString();

                    if (database.TryGetProperty("PasswordEncrypted", out var encrypted))
                        passwordEncrypted = encrypted.GetString();
                }

                if (connectionString is null &&
                    root.TryGetProperty("ConnectionStrings", out var connections) &&
                    connections.TryGetProperty("Labsis", out var labsisConnectionString))
                    connectionString = labsisConnectionString.GetString();

                return connectionString;
            }
            catch (JsonException ex)
            {
                throw new InvalidOperationException($"El archivo {path} no es un JSON válido.", ex);
            }
        }
    }
}
