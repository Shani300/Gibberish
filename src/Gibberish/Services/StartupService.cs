using System;
using System.Diagnostics;
using Gibberish.Services.Abstractions;
using Microsoft.Win32;

namespace Gibberish.Services
{
    /// <summary>"Start with Windows" through the per-user Run key (no admin rights needed).</summary>
    internal sealed class StartupService : IStartupService
    {
        private const string RunKeyPath = @"SOFTWARE\Microsoft\Windows\CurrentVersion\Run";

        private readonly string _valueName;
        private readonly string _command;
        private readonly string _legacyValueName;

        /// <param name="valueName">Name of the Run-key entry.</param>
        /// <param name="command">Full command line to store (already quoted).</param>
        /// <param name="legacyValueName">An entry from a previous name of the program, removed on sight (optional).</param>
        public StartupService(string valueName, string command, string legacyValueName = null)
        {
            if (string.IsNullOrEmpty(valueName)) throw new ArgumentException("Value name is required.", nameof(valueName));
            if (string.IsNullOrEmpty(command)) throw new ArgumentException("Command is required.", nameof(command));
            _valueName = valueName;
            _command = command;
            _legacyValueName = legacyValueName;
        }

        public bool IsEnabled
        {
            get
            {
                try
                {
                    using (RegistryKey key = Registry.CurrentUser.OpenSubKey(RunKeyPath))
                    {
                        return key != null && key.GetValue(_valueName) != null;
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine("Startup read failed: " + ex.Message);
                    return false;
                }
            }
        }

        public bool SetEnabled(bool enabled)
        {
            try
            {
                using (RegistryKey key = Registry.CurrentUser.CreateSubKey(RunKeyPath))
                {
                    if (key == null) return false;
                    RemoveLegacyEntry(key);
                    if (enabled) key.SetValue(_valueName, _command);
                    else key.DeleteValue(_valueName, false);
                }
                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Startup write failed: " + ex.Message);
                return false;
            }
        }

        public void RefreshPath()
        {
            // A legacy entry means the user had auto-start on under the old name: carry that over.
            bool hadLegacy = HasLegacyEntry();
            if (hadLegacy || IsEnabled) SetEnabled(true);
        }

        private bool HasLegacyEntry()
        {
            if (string.IsNullOrEmpty(_legacyValueName)) return false;
            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(RunKeyPath))
                {
                    return key != null && key.GetValue(_legacyValueName) != null;
                }
            }
            catch (Exception)
            {
                return false;
            }
        }

        private void RemoveLegacyEntry(RegistryKey runKey)
        {
            if (!string.IsNullOrEmpty(_legacyValueName))
                runKey.DeleteValue(_legacyValueName, false);
        }
    }
}
