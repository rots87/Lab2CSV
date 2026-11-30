using System.Text;

namespace Lab2CSV.Services
{
    public static class EncodingConfig
    {
        private static readonly object Gate = new();
        private static bool _registered;

        public static void EnsureRegistered()
        {
            if (_registered) return;

            lock (Gate)
            {
                if (_registered) return;
                Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
                _registered = true;
            }
        }
    }
}
