using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Gibberish.Models;
using Gibberish.Services.Abstractions;
using Gma.System.MouseKeyHook;

namespace Gibberish.Services
{
    /// <summary>
    /// Wraps the global keyboard/mouse hook. Handlers only raise an event and return at once;
    /// the real work happens elsewhere. The shortcuts are injected, so adding one needs no change here.
    /// Must be created and used on the UI thread.
    /// </summary>
    internal sealed class HotkeyListener : IHotkeyListener
    {
        private readonly IReadOnlyList<Hotkey> _hotkeys;
        private IKeyboardMouseEvents _hook;
        private Keys? _swallowedKey;
        private bool _middleButtonSwallowed;

        public HotkeyListener(IEnumerable<Hotkey> hotkeys)
        {
            if (hotkeys == null) throw new ArgumentNullException(nameof(hotkeys));
            _hotkeys = hotkeys.ToList();
        }

        public IReadOnlyList<Hotkey> Hotkeys
        {
            get { return _hotkeys; }
        }

        public bool Paused { get; set; }

        public bool MiddleClickEnabled { get; set; }

        public event Action<ConversionScope> ConversionRequested;

        public void Start()
        {
            if (_hook != null) return;
            _hook = Hook.GlobalEvents();
            _hook.KeyDown += OnKeyDown;
            _hook.KeyUp += OnKeyUp;
            _hook.MouseDownExt += OnMouseDown;
            _hook.MouseUpExt += OnMouseUp;
        }

        public void Stop()
        {
            if (_hook == null) return;
            _hook.KeyDown -= OnKeyDown;
            _hook.KeyUp -= OnKeyUp;
            _hook.MouseDownExt -= OnMouseDown;
            _hook.MouseUpExt -= OnMouseUp;
            _hook.Dispose();
            _hook = null;
            _swallowedKey = null;
            _middleButtonSwallowed = false;
        }

        public void Restart()
        {
            Stop();
            Start();
        }

        public void Dispose()
        {
            Stop();
        }

        private void OnKeyDown(object sender, KeyEventArgs e)
        {
            if (Paused || !e.Control || !e.Shift || e.Alt) return;

            Hotkey match = FindHotkey(e.KeyCode);
            if (match == null) return;

            e.Handled = true;                              // the foreground program must not also see e.g. "Redo"
            if (_swallowedKey == e.KeyCode) return;        // key auto-repeat while held: ignore
            _swallowedKey = e.KeyCode;

            Raise(match.Scope);
        }

        private void OnKeyUp(object sender, KeyEventArgs e)
        {
            if (_swallowedKey == e.KeyCode)
            {
                _swallowedKey = null;
                e.Handled = true;
            }
        }

        private void OnMouseDown(object sender, MouseEventExtArgs e)
        {
            if (e.Button != MouseButtons.Middle || Paused || !MiddleClickEnabled) return;

            e.Handled = true;
            _middleButtonSwallowed = true;
            Raise(ConversionScope.Selection);
        }

        private void OnMouseUp(object sender, MouseEventExtArgs e)
        {
            // Swallow the matching "up" too, otherwise the foreground program gets an unpaired release.
            if (e.Button == MouseButtons.Middle && _middleButtonSwallowed)
            {
                _middleButtonSwallowed = false;
                e.Handled = true;
            }
        }

        private Hotkey FindHotkey(Keys key)
        {
            foreach (Hotkey hotkey in _hotkeys)
            {
                if (hotkey.Key == key) return hotkey;
            }
            return null;
        }

        private void Raise(ConversionScope scope)
        {
            Action<ConversionScope> handler = ConversionRequested;
            if (handler != null) handler(scope);
        }
    }
}
