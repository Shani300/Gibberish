namespace Gibberish.Services.Abstractions
{
    /// <summary>Reads modifier state and injects the few shortcuts a conversion needs.</summary>
    internal interface IKeyboardInput
    {
        bool IsAnyModifierDown();
        bool SendSelectAll();
        bool SendCopy();
        bool SendPaste();
    }
}
