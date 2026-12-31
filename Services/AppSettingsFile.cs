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

            try
            {
                JsonObject root = ReadExistingRoot(jsonPath);

                if (root.TryGetPropertyValue(DatabaseSection, out JsonNode? databaseNode))
                {
                    if (databaseNode is not JsonObject database)
                        throw new InvalidOperationException(
                            $"La sección \"{DatabaseSection}\" de {jsonPath} no es un objeto JSON. Corrija el JSON antes de continuar.");
                    database[PasswordEncryptedKey] = passwordEncrypted;
                }
                else
                {
                    root[DatabaseSection] = new JsonObject { [PasswordEncryptedKey] = passwordEncrypted };
                }

                WriteRoot(jsonPath, root);
            }
            catch (ArgumentException ex)
            {
                throw new InvalidOperationException(
                    $"El archivo {jsonPath} contiene claves duplicadas. Corrija el JSON antes de continuar.", ex);
            }
        }

        private static JsonObject ReadExistingRoot(string jsonPath)
        {
            if (!File.Exists(jsonPath)) return new JsonObject();

            string content = File.ReadAllText(jsonPath);
            if (string.IsNullOrWhiteSpace(content)) return new JsonObject();

            var documentOptions = new JsonDocumentOptions
            {
                CommentHandling = JsonCommentHandling.Skip,
                AllowTrailingCommas = true
            };

            try
            {
                JsonNode? node = JsonNode.Parse(content, documentOptions: documentOptions);
                return node as JsonObject
                    ?? throw new InvalidOperationException(
                        $"El archivo {jsonPath} no contiene un objeto JSON raíz. Corrija el JSON antes de continuar.");
            }
            catch (JsonException ex)
            {
                throw new InvalidOperationException(
                    $"El archivo {jsonPath} contiene un JSON inválido: {ex.Message} Corrija el JSON antes de continuar.", ex);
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
