using System;
using System.Collections.Generic;
using Gibberish.Models;

namespace Gibberish.Services.Abstractions
{
    /// <summary>Global shortcut / mouse-button detection. Must be used on the UI thread.</summary>
    internal interface IHotkeyListener : IDisposable
    {
        IReadOnlyList<Hotkey> Hotkeys { get; }

        bool Paused { get; set; }

        bool MiddleClickEnabled { get; set; }

        event Action<ConversionScope> ConversionRequested;

        void Start();
        void Stop();

        /// <summary>Re-installs the hook (Windows may drop it across sleep / lock).</summary>
        void Restart();
    }
}
