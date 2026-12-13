using System;
using System.Diagnostics;
using System.Threading;
using Gibberish.Models;
using Gibberish.Services.Abstractions;

namespace Gibberish.Services
{
    /// <summary>
    /// One conversion, start to finish: wait for the shortcut keys to be released, copy the text,
    /// convert it, paste it over the original and put the user's clipboard back.
    /// It only coordinates; every capability it needs comes in through an interface.
    /// In Debug builds each step logs its timing to the Output window ("[Gibberish] +123 ms ...").
    /// </summary>
    internal sealed class ConversionWorkflow : IConversionWorkflow
    {
        private readonly ILayoutConverter _converter;
        private readonly IKeyboardInput _keyboard;
        private readonly IClipboardService _clipboard;
        private readonly IClipboardChangeDetector _clipboardChanges;
        private readonly ConversionOptions _options;

        public ConversionWorkflow(
            ILayoutConverter converter,
            IKeyboardInput keyboard,
            IClipboardService clipboard,
            IClipboardChangeDetector clipboardChanges,
            ConversionOptions options)
        {
            if (converter == null) throw new ArgumentNullException(nameof(converter));
            if (keyboard == null) throw new ArgumentNullException(nameof(keyboard));
            if (clipboard == null) throw new ArgumentNullException(nameof(clipboard));
            if (clipboardChanges == null) throw new ArgumentNullException(nameof(clipboardChanges));
            if (options == null) throw new ArgumentNullException(nameof(options));

            _converter = converter;
            _keyboard = keyboard;
            _clipboard = clipboard;
            _clipboardChanges = clipboardChanges;
            _options = options;
        }

        public ConversionResult Execute(ConversionScope scope)
        {
            var clock = Stopwatch.StartNew();
            Trace(clock, "request: " + scope);

            // The shortcut itself is still physically held. Injecting Ctrl+C while Shift is down
            // would send Ctrl+Shift+C (DevTools in browsers), so wait for release - or give up.
            if (!WaitForModifiersRelease())
            {
                Trace(clock, "modifier keys still held - gave up");
                return ConversionResult.ModifiersHeld;
            }
            Trace(clock, "modifier keys released");

            if (scope == ConversionScope.EntireField)
            {
                _keyboard.SendSelectAll();
                Thread.Sleep(_options.SelectAllSettleMs);
                Trace(clock, "Ctrl+A sent");
            }

            ClipboardSnapshot original = _clipboard.Capture();
            Trace(clock, "clipboard saved (" + original.State + ")");

            uint sequenceBefore = _clipboardChanges.GetSequenceNumber();
            _keyboard.SendCopy();
            bool copied = _clipboardChanges.WaitForChange(sequenceBefore, _options.CopyTimeoutMs);
            Trace(clock, copied ? "copy arrived" : "copy TIMED OUT");

            // Nothing was copied (no selection / program too slow): the clipboard was never
            // touched by us, so there is nothing to restore.
            if (!copied) return ConversionResult.NoTextCopied;

            try
            {
                string text = _clipboard.ReadText();
                Trace(clock, "text read");

                string converted = _converter.Convert(text);
                if (string.IsNullOrEmpty(converted) || converted == text) return ConversionResult.NothingToConvert;

                _clipboard.WriteTemporaryText(converted);
                _keyboard.SendPaste();
                Trace(clock, "converted text pasted");

                // The target program reads the clipboard asynchronously after Ctrl+V.
                Thread.Sleep(_options.PasteSettleMs);
                return ConversionResult.Converted;
            }
            finally
            {
                _clipboard.Restore(original);
                Trace(clock, "clipboard restored");
            }
        }

        private bool WaitForModifiersRelease()
        {
            var timer = Stopwatch.StartNew();
            while (_keyboard.IsAnyModifierDown())
            {
                if (timer.ElapsedMilliseconds > _options.ModifierReleaseTimeoutMs) return false;
                Thread.Sleep(10);
            }
            Thread.Sleep(20);
            return true;
        }

        [Conditional("DEBUG")]
        private static void Trace(Stopwatch clock, string what)
        {
            Debug.WriteLine("[Gibberish] +" + clock.ElapsedMilliseconds + " ms  " + what);
        }
    }
}
