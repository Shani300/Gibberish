using System;
using System.Collections.Generic;

namespace Gibberish.Models
{
    /// <summary>Immutable character-for-character mapping built from two parallel key tables.</summary>
    internal sealed class CharacterMap
    {
        private readonly Dictionary<char, char> _map = new Dictionary<char, char>();

        public CharacterMap(string from, string to)
        {
            if (from == null) throw new ArgumentNullException(nameof(from));
            if (to == null) throw new ArgumentNullException(nameof(to));
            if (from.Length != to.Length)
                throw new ArgumentException("Key tables must have the same length.");

            for (int i = 0; i < from.Length; i++)
            {
                _map[from[i]] = to[i];

                // Hebrew has no upper case, so "Shift + letter" maps to the same Hebrew letter.
                if (char.IsLower(from[i]))
                    _map[char.ToUpperInvariant(from[i])] = to[i];
            }
        }

        /// <summary>Returns the mapped character, or <paramref name="c"/> itself when it has no mapping.</summary>
        public char Map(char c)
        {
            char mapped;
            return _map.TryGetValue(c, out mapped) ? mapped : c;
        }
    }
}
