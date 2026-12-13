using System;
using System.Linq;
using System.Threading;
using System.Windows.Forms;
using Gibberish.Models;
using Gibberish.Native;
using Gibberish.Services;
using Gibberish.Services.Abstractions;

namespace Gibberish
{
    internal static class Program
    {
        [STAThread]
        private static void Main(string[] args)
        {
            bool startHidden = args.Any(a => string.Equals(a, AppInfo.TrayArgument, StringComparison.OrdinalIgnoreCase));

            // Two running copies would both hook the keyboard and convert the text twice
            // (which brings it back to the original). Allow only one.
            using (var mutex = new Mutex(true, AppInfo.SingleInstanceMutexName, out bool createdNew))
            {
                if (!createdNew)
                {
                    if (!startHidden)
                    {
                        MessageBox.Show(
                            "Gibberish כבר פועל ברקע.\nחפשו את הסמל שלו באזור ההודעות (ליד השעון).",
                            AppInfo.Name,
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information,
                            MessageBoxDefaultButton.Button1,
                            MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
                    }
                    return;
                }

                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);

                // Invisible window that may own the clipboard while we write to it (see ClipboardOwnerWindow).
                using (var clipboardOwner = new ClipboardOwnerWindow())
                {
                    Application.Run(CreateMainForm(startHidden, clipboardOwner.Handle));
                }
            }
        }

        /// <summary>
        /// Composition root: the only place that knows the concrete classes.
        /// Everything else depends on the interfaces in Services\Abstractions.
        /// </summary>
        private static MainForm CreateMainForm(bool startHidden, IntPtr clipboardOwner)
        {
            var options = new ConversionOptions();

            ILayoutConverter converter = new LayoutConverter(KeyboardLayoutPair.UsEnglishAndStandardHebrew());
            IConversionWorkflow workflow = new ConversionWorkflow(
                converter,
                new KeyboardInputService(),
                new ClipboardService(clipboardOwner),
                new ClipboardChangeDetector(),
                options);
            IConversionDispatcher dispatcher = new ConversionDispatcher(workflow);

            IHotkeyListener hotkeys = new HotkeyListener(new[]
            {
                new Hotkey(Keys.Z, ConversionScope.Selection),      // convert the selected text
                new Hotkey(Keys.A, ConversionScope.EntireField)     // convert all the text in the field
            });

            IStartupService startup = new StartupService(
                AppInfo.StartupValueName,
                "\"" + Application.ExecutablePath + "\" " + AppInfo.TrayArgument,
                AppInfo.LegacyStartupValueName);

            ISettingsService settings = new SettingsService();

            return new MainForm(hotkeys, dispatcher, startup, settings, startHidden);
        }
    }
}
