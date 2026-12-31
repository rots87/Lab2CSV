using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

namespace Lab2CSV.Services
{
    public static class SetDbPasswordCli
    {
        private const int AttachParentProcess = -1;

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool AttachConsole(int dwProcessId);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool AllocConsole();

        public static int Run()
        {
            if (!OperatingSystem.IsWindows())
            {
                Console.Error.WriteLine("El comando --set-db-password solo está disponible en Windows (usa DPAPI).");
                return 1;
            }

            AdjuntarConsola();

            try
            {
                string password = LeerPassword();
                if (string.IsNullOrEmpty(password))
                {
                    Console.Error.WriteLine("La contraseña no puede estar vacía. Operación cancelada.");
                    return 1;
                }

                string encrypted = DpapiPasswordProtector.Encrypt(password);
                string settingsPath = AppSettingsFile.DefaultSettingsPath();
                AppSettingsFile.SetDatabasePassword(settingsPath, encrypted);

                Console.WriteLine($"Contraseña cifrada guardada en Database:PasswordEncrypted de {settingsPath}");
                return 0;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error: {ex.Message}");
                return 1;
            }
        }

        private static void AdjuntarConsola()
        {
            if (!AttachConsole(AttachParentProcess))
                AllocConsole();

            Console.SetOut(new StreamWriter(Console.OpenStandardOutput()) { AutoFlush = true });
            Console.SetIn(new StreamReader(Console.OpenStandardInput()));
        }

        private static string LeerPassword()
        {
            Console.Write("Contraseña de la base de datos: ");
            var password = new StringBuilder();

            while (true)
            {
                ConsoleKeyInfo key = Console.ReadKey(intercept: true);
                if (key.Key == ConsoleKey.Enter)
                {
                    Console.WriteLine();
                    return password.ToString();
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
    }
}
