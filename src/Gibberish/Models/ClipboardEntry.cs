namespace Gibberish.Models
{
    /// <summary>One clipboard format and its raw bytes.</summary>
    internal sealed class ClipboardEntry
    {
        public ClipboardEntry(uint format, byte[] data)
        {
            Format = format;
            Data = data;
        }

        public uint Format { get; }

        public byte[] Data { get; }
    }
}
