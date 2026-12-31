using Lab2CSV.Services;

namespace Lab2CSV
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main(string[] args)
        {
            foreach (string arg in args)
            {
                if (!string.Equals(arg, "--set-db-password", StringComparison.OrdinalIgnoreCase)) continue;
                Environment.ExitCode = SetDbPasswordCli.Run();
                return;
            }

            EncodingConfig.EnsureRegistered();
            ApplicationConfiguration.Initialize();
            Application.Run(new FechasForm());
        }
    }
}
