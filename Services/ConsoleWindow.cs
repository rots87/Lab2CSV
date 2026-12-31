using System;
using System.Runtime.InteropServices;

namespace Lab2CSV.Services
{
    public static class ConsoleWindow
    {
        private const int SwHide = 0;
        private const uint ExclusiveConsoleProcessCount = 1;

        [DllImport("kernel32.dll")]
        private static extern IntPtr GetConsoleWindow();

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern uint GetConsoleProcessList(uint[] processList, uint processCount);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

        public static void HideOwnConsoleIfExclusive()
        {
            if (!OperatingSystem.IsWindows()) return;

            try
            {
                IntPtr consoleWindow = GetConsoleWindow();
                if (consoleWindow == IntPtr.Zero) return;

                uint[] processIds = new uint[2];
                uint count = GetConsoleProcessList(processIds, (uint)processIds.Length);
                if (count <= ExclusiveConsoleProcessCount)
                    ShowWindow(consoleWindow, SwHide);
            }
            catch
            {
                // Ocultar la consola es best-effort: nunca debe impedir el arranque de la UI.
            }
        }
    }
}
