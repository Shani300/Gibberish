using System;
using System.Diagnostics;
using Gibberish.Properties;
using Gibberish.Services.Abstractions;

namespace Gibberish.Services
{
    /// <summary>Per-user settings stored by the standard .NET settings mechanism.</summary>
    internal sealed class SettingsService : ISettingsService
    {
        public bool MiddleClickEnabled
        {
            get { return Settings.Default.MiddleClickEnabled; }
            set { Settings.Default.MiddleClickEnabled = value; }
        }

        public bool AutoStartConfigured
        {
            get { return Settings.Default.AutoStartConfigured; }
            set { Settings.Default.AutoStartConfigured = value; }
        }

        public void Save()
        {
            try
            {
                Settings.Default.Save();
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Saving settings failed: " + ex.Message);
            }
        }
    }
}
