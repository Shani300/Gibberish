using System.Windows.Forms;

namespace Gibberish.Models
{
    /// <summary>A "Ctrl + Shift + key" shortcut and the conversion it triggers.</summary>
    internal sealed class Hotkey
    {
        public Hotkey(Keys key, ConversionScope scope)
        {
            Key = key;
            Scope = scope;
        }

        public Keys Key { get; }

        public ConversionScope Scope { get; }

        public string Describe()
        {
            return "Ctrl + Shift + " + Key;
        }
    }
}
