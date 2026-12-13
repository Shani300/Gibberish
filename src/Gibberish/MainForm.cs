using System;
using System.Drawing;
using System.Windows.Forms;
using Gibberish.Models;
using Gibberish.Services.Abstractions;
using Microsoft.Win32;

namespace Gibberish
{
    /// <summary>
    /// The settings window and tray icon. It contains no conversion logic: it only wires the
    /// services it is given (see Program.CreateMainForm) to the controls.
    /// </summary>
    internal partial class MainForm : Form
    {
        private readonly IHotkeyListener _hotkeys;
        private readonly IConversionDispatcher _dispatcher;
        private readonly IStartupService _startup;
        private readonly ISettingsService _settings;

        private bool _suppressFirstShow;   // true when started hidden (auto-start): do not pop the window up
        private bool _exiting;             // true only when the user chose "Exit" (closing the window just hides it)
        private bool _trayHintShown;
        private bool _updatingUi;          // ignore CheckedChanged raised by our own code

        public MainForm(
            IHotkeyListener hotkeys,
            IConversionDispatcher dispatcher,
            IStartupService startup,
            ISettingsService settings,
            bool startHidden)
        {
            if (hotkeys == null) throw new ArgumentNullException(nameof(hotkeys));
            if (dispatcher == null) throw new ArgumentNullException(nameof(dispatcher));
            if (startup == null) throw new ArgumentNullException(nameof(startup));
            if (settings == null) throw new ArgumentNullException(nameof(settings));

            _hotkeys = hotkeys;
            _dispatcher = dispatcher;
            _startup = startup;
            _settings = settings;

            InitializeComponent();
            _suppressFirstShow = startHidden;
            if (startHidden) CreateHandle();   // BeginInvoke (used by the system-event handlers) needs a handle

            notifyIcon.Icon = new Icon(Icon, SystemInformation.SmallIconSize);
            notifyIcon.Visible = true;

            selectionKeyLabel.Text = DescribeHotkey(ConversionScope.Selection);
            entireKeyLabel.Text = DescribeHotkey(ConversionScope.EntireField);
            footerLabel.Text = "גרסה " + Application.ProductVersion + "   |   Shani Eytan © 2026";

            InitializeStartup();

            _updatingUi = true;
            middleClickCheckBox.Checked = _settings.MiddleClickEnabled;
            _updatingUi = false;

            _hotkeys.MiddleClickEnabled = middleClickCheckBox.Checked;
            _hotkeys.ConversionRequested += scope => _dispatcher.Request(scope);
            _dispatcher.Completed += OnConversionCompleted;
            _hotkeys.Start();

            SetPaused(false);

            // Windows can drop low-level hooks across sleep / lock; re-install them when we come back.
            SystemEvents.PowerModeChanged += OnPowerModeChanged;
            SystemEvents.SessionSwitch += OnSessionSwitch;
        }

        private string DescribeHotkey(ConversionScope scope)
        {
            foreach (Hotkey hotkey in _hotkeys.Hotkeys)
            {
                if (hotkey.Scope == scope) return hotkey.Describe();
            }
            return "-";
        }

        // ---------------------------------------------------------------- window / tray behaviour

        protected override void SetVisibleCore(bool value)
        {
            if (_suppressFirstShow) value = false;
            base.SetVisibleCore(value);
        }

        private void ShowMainWindow()
        {
            _suppressFirstShow = false;
            if (!Visible) Show();
            if (WindowState == FormWindowState.Minimized) WindowState = FormWindowState.Normal;
            Activate();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            if (e.Cancel) return;

            // The "X" button hides the window; the program keeps working from the tray.
            if (e.CloseReason == CloseReason.UserClosing && !_exiting)
            {
                e.Cancel = true;
                Hide();
                if (!_trayHintShown)
                {
                    _trayHintShown = true;
                    notifyIcon.ShowBalloonTip(3000, AppInfo.Name,
                        "התוכנה ממשיכה לפעול ברקע. לחיצה כפולה על הסמל פותחת את החלון.", ToolTipIcon.Info);
                }
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            SystemEvents.PowerModeChanged -= OnPowerModeChanged;
            SystemEvents.SessionSwitch -= OnSessionSwitch;
            _dispatcher.Completed -= OnConversionCompleted;
            _hotkeys.Dispose();
            _dispatcher.Dispose();
            notifyIcon.Visible = false;   // otherwise a "ghost" icon stays in the tray until hovered
            base.OnFormClosed(e);
        }

        private void openMenuItem_Click(object sender, EventArgs e)
        {
            ShowMainWindow();
        }

        private void exitMenuItem_Click(object sender, EventArgs e)
        {
            _exiting = true;
            Close();
        }

        // ---------------------------------------------------------------- settings

        private void InitializeStartup()
        {
            if (!_settings.AutoStartConfigured)
            {
                // First run: keep the old behaviour (start with Windows), but now it is a visible, reversible choice.
                _startup.SetEnabled(true);
                _settings.AutoStartConfigured = true;
                _settings.Save();
            }
            else
            {
                _startup.RefreshPath();
            }

            _updatingUi = true;
            startupCheckBox.Checked = _startup.IsEnabled;
            _updatingUi = false;
        }

        private void startupCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (_updatingUi) return;

            if (!_startup.SetEnabled(startupCheckBox.Checked))
            {
                _updatingUi = true;
                startupCheckBox.Checked = _startup.IsEnabled;
                _updatingUi = false;
                MessageBox.Show(this, "לא ניתן לעדכן את ההפעלה האוטומטית.", AppInfo.Name,
                    MessageBoxButtons.OK, MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button1, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
            }
        }

        private void middleClickCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (_updatingUi) return;

            _hotkeys.MiddleClickEnabled = middleClickCheckBox.Checked;
            _settings.MiddleClickEnabled = middleClickCheckBox.Checked;
            _settings.Save();
        }

        // ---------------------------------------------------------------- pause / resume

        private void pauseButton_Click(object sender, EventArgs e)
        {
            SetPaused(!_hotkeys.Paused);
        }

        private void SetPaused(bool paused)
        {
            _hotkeys.Paused = paused;
            statusLabel.Text = paused ? "● מושהה" : "● פעיל";
            statusLabel.ForeColor = paused ? Color.DarkOrange : Color.SeaGreen;
            pauseButton.Text = paused ? "המשך" : "השהה";
            pauseMenuItem.Text = paused ? "המשך פעולה" : "השהה זמנית";
            notifyIcon.Text = AppInfo.Name + (paused ? " - מושהה" : " - פעיל");
        }

        // ---------------------------------------------------------------- feedback

        // Raised on the conversion thread. A silent failure is what made the old version feel broken,
        // so tell the user when "convert everything" or any conversion did not complete.
        // (A middle-click with nothing selected is normal and stays silent.)
        private void OnConversionCompleted(ConversionScope scope, ConversionResult result)
        {
            bool failed = result == ConversionResult.Failed
                || (result == ConversionResult.NoTextCopied && scope == ConversionScope.EntireField);
            if (!failed || !IsHandleCreated || IsDisposed) return;

            BeginInvoke((MethodInvoker)delegate
            {
                notifyIcon.ShowBalloonTip(2500, AppInfo.Name,
                    "ההמרה לא הושלמה. נסו שוב.", ToolTipIcon.Warning);
            });
        }

        // ---------------------------------------------------------------- hook health

        private void OnPowerModeChanged(object sender, PowerModeChangedEventArgs e)
        {
            if (e.Mode == PowerModes.Resume) RestartHook();
        }

        private void OnSessionSwitch(object sender, SessionSwitchEventArgs e)
        {
            if (e.Reason == SessionSwitchReason.SessionUnlock
                || e.Reason == SessionSwitchReason.SessionLogon
                || e.Reason == SessionSwitchReason.ConsoleConnect
                || e.Reason == SessionSwitchReason.RemoteConnect)
            {
                RestartHook();
            }
        }

        private void RestartHook()
        {
            // SystemEvents are raised on a background thread; the hook must be (re)installed on the UI thread.
            if (!IsHandleCreated || IsDisposed) return;
            BeginInvoke((MethodInvoker)delegate
            {
                if (!_exiting) _hotkeys.Restart();
            });
        }
    }
}
