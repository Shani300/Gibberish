using System.Collections.Generic;

namespace Gibberish.Models
{
    /// <summary>A copy of the clipboard content, taken so it can be put back after a conversion.</summary>
    internal sealed class ClipboardSnapshot
    {
        public ClipboardSnapshot(ClipboardSnapshotState state, IReadOnlyList<ClipboardEntry> entries)
        {
            State = state;
            Entries = entries ?? new ClipboardEntry[0];
        }

        public ClipboardSnapshotState State { get; }

        /// <summary>The saved formats. Only filled when <see cref="State"/> is <see cref="ClipboardSnapshotState.Captured"/>.</summary>
        public IReadOnlyList<ClipboardEntry> Entries { get; }
    }
}
