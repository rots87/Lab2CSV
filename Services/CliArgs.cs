using System;

namespace Lab2CSV.Services
{
    public static class CliArgs
    {
        public const string SetDbPasswordFlag = "--set-db-password";

        public static bool IsSetDbPassword(string[] args)
        {
            if (args is null) return false;
            foreach (string arg in args)
            {
                if (string.Equals(arg, SetDbPasswordFlag, StringComparison.OrdinalIgnoreCase))
                    return true;
            }
            return false;
        }
    }
}
