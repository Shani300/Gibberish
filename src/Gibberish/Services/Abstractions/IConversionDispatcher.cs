using System;
using Gibberish.Models;

namespace Gibberish.Services.Abstractions
{
    /// <summary>Accepts conversion requests without blocking the caller and runs them one at a time.</summary>
    internal interface IConversionDispatcher : IDisposable
    {
        /// <summary>
        /// Returns immediately. While one conversion runs, one further request is remembered and
        /// run afterwards; more than that are dropped.
        /// </summary>
        void Request(ConversionScope scope);

        /// <summary>Raised (on a background thread) when a request has finished.</summary>
        event Action<ConversionScope, ConversionResult> Completed;
    }
}
