using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

namespace Lab2CSV.Services
{
    public static class SetDbPasswordCli
    {
        private const string PasswordPrompt = "Contraseña de la base de datos: ";
        private const string PressKeyToContinue = "Presione una tecla para continuar...";

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool AllocConsole();

        public static int Run()
        {
            if (!OperatingSystem.IsWindows())
            {
                Console.Error.WriteLine("El comando --set-db-password solo está disponible en Windows (usa DPAPI).");
                return 1;
            }

            bool ownConsole = false;
            int exitCode;
            try
            {
                if (!Console.IsInputRedirected)
                {
                    ownConsole = AllocConsole();
                    RebindingStandardStreams();
                }

                exitCode = ExecutePasswordRegistration();
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error: {ex.Message}");
                exitCode = 1;
            }

            FinalizeConsole(ownConsole);
            return exitCode;
        }

        private static int ExecutePasswordRegistration()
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

        private static void RebindingStandardStreams()
        {
            try
            {
                Console.SetOut(new StreamWriter(Console.OpenStandardOutput()) { AutoFlush = true });
                Console.SetIn(new StreamReader(Console.OpenStandardInput()));
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"No se pudo preparar la consola: {ex.Message}");
            }
        }

        private static string? ReadPassword()
        {
            Console.Write(PasswordPrompt);

            if (Console.IsInputRedirected)
            {
                string? line = Console.ReadLine();
                return line ?? string.Empty;
            }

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
                    if (password.Length > 0)
                    {
                        password.Length--;
                        Console.Write("\b \b");
                    }
                    continue;
                }

                if (key.KeyChar != '\0' && !char.IsControl(key.KeyChar))
                {
                    password.Append(key.KeyChar);
                    Console.Write('*');
                }
            }
        }

        private static void FinalizeConsole(bool ownConsole)
        {
            Console.Out.Flush();

            if (ownConsole && !Console.IsInputRedirected)
            {
                Console.Write(PressKeyToContinue);
                Console.Out.Flush();
                Console.ReadKey(intercept: true);
            }
        }
    }
}
