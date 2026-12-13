namespace Gibberish.Models
{
    /// <summary>What a conversion request operates on.</summary>
    internal enum ConversionScope
    {
        /// <summary>Only the text that is currently selected.</summary>
        Selection,

        /// <summary>Everything in the focused field (Ctrl+A is sent first).</summary>
        EntireField
    }
}
