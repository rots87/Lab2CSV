using System;
using System.IO;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Lab2CSV.Services
{
    public static class AppSettingsFile
    {
        private const string SettingsFileName = "appsettings.json";
        private const string DatabaseSection = "Database";
        private const string PasswordEncryptedKey = "PasswordEncrypted";

        public static string DefaultSettingsPath()
        {
            return Path.Combine(AppContext.BaseDirectory, SettingsFileName);
        }

        public static void SetDatabasePassword(string jsonPath, string passwordEncrypted)
        {
            if (string.IsNullOrWhiteSpace(jsonPath))
                throw new ArgumentException("La ruta del archivo de configuración no puede estar vacía.", nameof(jsonPath));

            JsonObject root = ReadExistingRoot(jsonPath);
            if (root[DatabaseSection] is not JsonObject database)
            {
                database = new JsonObject();
                root[DatabaseSection] = database;
            }
            database[PasswordEncryptedKey] = passwordEncrypted;

            WriteRoot(jsonPath, root);
        }

        private static JsonObject ReadExistingRoot(string jsonPath)
        {
            if (!File.Exists(jsonPath)) return new JsonObject();

            string content = File.ReadAllText(jsonPath);
            if (string.IsNullOrWhiteSpace(content)) return new JsonObject();

            try
            {
                JsonNode? node = JsonNode.Parse(content);
                return node as JsonObject
                    ?? throw new InvalidOperationException(
                        $"El archivo {jsonPath} no contiene un objeto JSON raíz.");
            }
            catch (JsonException ex)
            {
                throw new InvalidOperationException(
                    $"El archivo {jsonPath} no es un JSON válido. Corríjalo o elimínelo antes de continuar.", ex);
            }
        }

        private static void WriteRoot(string jsonPath, JsonObject root)
        {
            string? directory = Path.GetDirectoryName(jsonPath);
            if (!string.IsNullOrEmpty(directory)) Directory.CreateDirectory(directory);

            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };
            string json = root.ToJsonString(options) + Environment.NewLine;
            File.WriteAllText(jsonPath, json, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
        }
    }
}
