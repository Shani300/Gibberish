namespace Gibberish.Services.Abstractions
{
    /// <summary>"Start with Windows" for the current user.</summary>
    internal interface IStartupService
    {
        bool IsEnabled { get; }

        bool SetEnabled(bool enabled);

        /// <summary>If auto-start is on, makes sure it points to the program that is running now.</summary>
        void RefreshPath();
    }
}
