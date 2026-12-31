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
            if (CliArgs.IsSetDbPassword(args))
            {
                Environment.ExitCode = SetDbPasswordCli.Run();
                return;
            }

            ConsoleWindow.HideOwnConsoleIfExclusive();
            EncodingConfig.EnsureRegistered();
            ApplicationConfiguration.Initialize();
            Application.Run(new FechasForm());
        }
    }
}
