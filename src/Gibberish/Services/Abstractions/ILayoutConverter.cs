namespace Gibberish.Services.Abstractions
{
    /// <summary>Converts text typed with the wrong keyboard layout.</summary>
    internal interface ILayoutConverter
    {
        /// <summary>Returns the converted text; text with no convertible letters is returned unchanged.</summary>
        string Convert(string input);
    }
}
