namespace Gibberish.Models
{
    /// <summary>
    /// Two keyboard layouts described key for key: the n-th character of one table is typed with
    /// the same physical key as the n-th character of the other.
    /// </summary>
    internal sealed class KeyboardLayoutPair
    {
        public KeyboardLayoutPair(string englishKeys, string hebrewKeys)
        {
            EnglishToHebrew = new CharacterMap(englishKeys, hebrewKeys);
            HebrewToEnglish = new CharacterMap(hebrewKeys, englishKeys);
        }

        public CharacterMap EnglishToHebrew { get; }

        public CharacterMap HebrewToEnglish { get; }

        /// <summary>US English and the standard Hebrew layout (33 keys, same order in both strings).</summary>
        public static KeyboardLayoutPair UsEnglishAndStandardHebrew()
        {
            return new KeyboardLayoutPair(
                "qwertyuiop[]asdfghjkl;'zxcvbnm,./",
                "/'קראטוןםפ][שדגכעיחלךף,זסבהנמצתץ.");
        }
    }
}
