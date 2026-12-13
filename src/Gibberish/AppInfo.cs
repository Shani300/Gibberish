namespace Gibberish
{
    /// <summary>Names and identifiers used across the application.</summary>
    internal static class AppInfo
    {
        public const string Name = "Gibberish";

        /// <summary>Command-line switch used by the auto-start entry: start hidden in the tray.</summary>
        public const string TrayArgument = "--tray";

        // "Local\" = one instance per Windows session.
        public const string SingleInstanceMutexName = @"Local\Gibberish.SingleInstance";

        public const string StartupValueName = "Gibberish";

        /// <summary>The program's previous name; its auto-start entry is migrated and removed.</summary>
        public const string LegacyStartupValueName = "ShaniConverts";
    }
}
