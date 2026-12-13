using System;
using System.Text;
using Gibberish.Models;
using Gibberish.Services.Abstractions;

namespace Gibberish.Services
{
    /// <summary>
    /// Pure text logic (no UI, no clipboard): converts text between two keyboard layouts key for key.
    /// Every character is converted on its own: Hebrew letters become the English key and Latin
    /// letters become the Hebrew key, so a string that mixes both scripts has both parts swapped.
    /// The layouts are injected, so supporting another pair of layouts needs no change here.
    /// </summary>
    internal sealed class LayoutConverter : ILayoutConverter
    {
        private enum Script { None, Hebrew, Latin }

        private readonly KeyboardLayoutPair _layouts;

        public LayoutConverter(KeyboardLayoutPair layouts)
        {
            if (layouts == null) throw new ArgumentNullException(nameof(layouts));
            _layouts = layouts;
        }

        public string Convert(string input)
        {
            if (string.IsNullOrEmpty(input)) return input;

            Script dominant = FindDominantScript(input);
            if (dominant == Script.None) return input;   // no letters at all: nothing to convert

            var result = new StringBuilder(input.Length);
            for (int i = 0; i < input.Length; i++)
                result.Append(ConvertCharacter(input, i, dominant));
            return result.ToString();
        }

        private char ConvertCharacter(string text, int index, Script dominant)
        {
            char c = text[index];

            // Letters have an unambiguous direction: each goes to the other layout.
            Script own = GetScript(c);
            if (own == Script.Hebrew) return _layouts.HebrewToEnglish.Map(c);
            if (own == Script.Latin) return _layouts.EnglishToHebrew.Map(c);

            // Punctuation such as , . / ' [ ] is a key in both layouts, so it is ambiguous.
            // It follows the script of the word it is attached to; if the word has no letters,
            // it follows the script that dominates the whole text.
            Script context = FindScriptNearby(text, index);
            if (context == Script.None) context = dominant;

            return context == Script.Hebrew
                ? _layouts.HebrewToEnglish.Map(c)
                : _layouts.EnglishToHebrew.Map(c);
        }

        private static Script FindDominantScript(string text)
        {
            int hebrew = 0, latin = 0;
            foreach (char c in text)
            {
                Script script = GetScript(c);
                if (script == Script.Hebrew) hebrew++;
                else if (script == Script.Latin) latin++;
            }

            if (hebrew == 0 && latin == 0) return Script.None;
            return hebrew >= latin ? Script.Hebrew : Script.Latin;
        }

        /// <summary>The script of the closest letter in the same word (stops at whitespace). Left wins ties.</summary>
        private static Script FindScriptNearby(string text, int index)
        {
            bool leftOpen = true, rightOpen = true;
            for (int distance = 1; leftOpen || rightOpen; distance++)
            {
                if (leftOpen)
                {
                    int i = index - distance;
                    if (i < 0 || char.IsWhiteSpace(text[i])) leftOpen = false;
                    else
                    {
                        Script script = GetScript(text[i]);
                        if (script != Script.None) return script;
                    }
                }

                if (rightOpen)
                {
                    int i = index + distance;
                    if (i >= text.Length || char.IsWhiteSpace(text[i])) rightOpen = false;
                    else
                    {
                        Script script = GetScript(text[i]);
                        if (script != Script.None) return script;
                    }
                }
            }
            return Script.None;
        }

        private static Script GetScript(char c)
        {
            if (c >= '\u05D0' && c <= '\u05EA') return Script.Hebrew;
            if ((c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z')) return Script.Latin;
            return Script.None;
        }
    }
}