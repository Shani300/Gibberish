using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Threading;
using Gibberish.Models;
using Gibberish.Services.Abstractions;

namespace Gibberish.Services
{
    /// <summary>
    /// Runs conversions one at a time on a dedicated background thread. This keeps the
    /// keyboard/mouse hook thread free: Windows silently removes a low-level hook whose callback
    /// thread is blocked for too long.
    /// While one conversion runs, one more request is remembered (so a quick second press is not
    /// lost); anything beyond that is dropped.
    /// </summary>
    internal sealed class ConversionDispatcher : IConversionDispatcher
    {
        private readonly IConversionWorkflow _workflow;
        private readonly BlockingCollection<ConversionScope> _queue = new BlockingCollection<ConversionScope>(1);

        public ConversionDispatcher(IConversionWorkflow workflow)
        {
            if (workflow == null) throw new ArgumentNullException(nameof(workflow));
            _workflow = workflow;

            new Thread(WorkLoop) { IsBackground = true, Name = "Gibberish.Conversion" }.Start();
        }

        public event Action<ConversionScope, ConversionResult> Completed;

        public void Request(ConversionScope scope)
        {
            try
            {
                _queue.TryAdd(scope);   // false when a request is already waiting: drop this one
            }
            catch (InvalidOperationException)
            {
                // already disposed
            }
        }

        public void Dispose()
        {
            _queue.CompleteAdding();
        }

        private void WorkLoop()
        {
            foreach (ConversionScope scope in _queue.GetConsumingEnumerable())
            {
                ConversionResult result;
                try
                {
                    result = _workflow.Execute(scope);
                }
                catch (Exception ex)
                {
                    Debug.WriteLine("Conversion failed: " + ex);
                    result = ConversionResult.Failed;
                }

                Action<ConversionScope, ConversionResult> handler = Completed;
                if (handler != null)
                {
                    try { handler(scope, result); }
                    catch (Exception ex) { Debug.WriteLine("Completed handler failed: " + ex.Message); }
                }
            }
        }
    }
}
