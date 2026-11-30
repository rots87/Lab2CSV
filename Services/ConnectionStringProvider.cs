using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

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
                string? connectionString = ReadFromJson(path);
                if (!string.IsNullOrWhiteSpace(connectionString)) return connectionString;
            }

            throw new InvalidOperationException(
                $"No se encontró la cadena de conexión. Defina {EnvironmentVariableName} o cree {SettingsFileName} " +
                "junto al ejecutable con la clave Database:ConnectionString. Use appsettings.Example.json como plantilla.");
        }

        private static IEnumerable<string> EnumerateCandidatePaths()
        {
            string baseDirectory = Path.Combine(AppContext.BaseDirectory, SettingsFileName);
            yield return baseDirectory;

            string currentDirectory = Path.Combine(Directory.GetCurrentDirectory(), SettingsFileName);
            if (!string.Equals(currentDirectory, baseDirectory, StringComparison.OrdinalIgnoreCase))
                yield return currentDirectory;
        }

        private static string? ReadFromJson(string path)
        {
            try
            {
                using var document = JsonDocument.Parse(File.ReadAllText(path));
                var root = document.RootElement;

                if (root.TryGetProperty("Database", out var database) &&
                    database.TryGetProperty("ConnectionString", out var databaseConnectionString))
                    return databaseConnectionString.GetString();

                if (root.TryGetProperty("ConnectionStrings", out var connections) &&
                    connections.TryGetProperty("Labsis", out var labsisConnectionString))
                    return labsisConnectionString.GetString();

                return null;
            }
            catch (JsonException ex)
            {
                throw new InvalidOperationException($"El archivo {path} no es un JSON válido.", ex);
            }
        }
    }
}
