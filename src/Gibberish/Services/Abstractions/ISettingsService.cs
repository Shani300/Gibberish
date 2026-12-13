namespace Gibberish.Services.Abstractions
{
    /// <summary>Persistent per-user settings.</summary>
    internal interface ISettingsService
    {
        bool MiddleClickEnabled { get; set; }

        /// <summary>True once the first-run auto-start decision has been made.</summary>
        bool AutoStartConfigured { get; set; }

        void Save();
    }
}
