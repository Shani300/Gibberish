using Gibberish.Models;

namespace Gibberish.Services.Abstractions
{
    /// <summary>The complete copy - convert - paste procedure for one request. Blocking: call it from a background thread.</summary>
    internal interface IConversionWorkflow
    {
        ConversionResult Execute(ConversionScope scope);
    }
}
