using System;
using System.Collections.Generic;

namespace Rajeshwari.Scoring
{
    /// <summary>
    /// Keeps scores in memory only. Useful for tests and for scores that should not outlive the session.
    /// </summary>
    /// <remarks>Nothing is persisted, so <see cref="Flush"/> does nothing. Main thread only, not thread-safe.</remarks>
    public sealed class InMemoryScoreStorage : IScoreStorage
    {
        private readonly Dictionary<string, int> values = new Dictionary<string, int>(StringComparer.Ordinal);

        /// <inheritdoc />
        public bool TryLoad(string id, out int value) => values.TryGetValue(id, out value);

        /// <inheritdoc />
        public void Save(string id, int value) => values[id] = value;

        /// <inheritdoc />
        public void Flush()
        {
        }
    }
}
