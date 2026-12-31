using System;
using System.IO;
using System.Text;

namespace Lab2CSV.Services
{
    public static class SetDbPasswordCli
    {
        private const string PasswordPrompt = "Contraseña de la base de datos: ";

        public static int Run()
        {
            if (!OperatingSystem.IsWindows())
            {
                Console.Error.WriteLine("El comando --set-db-password solo está disponible en Windows (usa DPAPI).");
                return 1;
            }

            try
            {
                return RegisterPassword();
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error: {ex.Message}");
                return 1;
            }
        }

        private static int RegisterPassword()
        {
            string? password = ReadPassword();
            if (password is null)
            {
                Console.Error.WriteLine("Operación cancelada.");
                return 1;
            }
            if (password.Length == 0)
            {
                Console.Error.WriteLine("La contraseña no puede estar vacía. Operación cancelada.");
                return 1;
            }

            string encrypted = DpapiPasswordProtector.Encrypt(password);
            string settingsPath = AppSettingsFile.DefaultSettingsPath();
            bool existed = File.Exists(settingsPath);
            AppSettingsFile.SetDatabasePassword(settingsPath, encrypted);

            string fileState = existed ? "archivo existente actualizado" : "archivo creado";
            Console.WriteLine($"Contraseña cifrada guardada en Database:PasswordEncrypted de {settingsPath} ({fileState}).");
            return 0;
        }

        private static string? ReadPassword()
        {
            if (Console.IsInputRedirected)
                return Console.ReadLine() ?? string.Empty;

            Console.Write(PasswordPrompt);

            var password = new StringBuilder();
            while (true)
            {
                ConsoleKeyInfo key = Console.ReadKey(intercept: true);

                if (key.Key == ConsoleKey.Enter)
                {
                    Console.WriteLine();
                    return password.ToString();
                }

                if (key.Key == ConsoleKey.Escape)
                {
                    Console.WriteLine();
                    return null;
                }

                if (key.Key == ConsoleKey.Backspace)
                {
                    if (password.Length > 0) password.Length--;
                    continue;
                }

                if (key.KeyChar != '\0' && !char.IsControl(key.KeyChar))
                    password.Append(key.KeyChar);
            }
        }
    }
}
