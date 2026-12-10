using System;
using System.Collections.Generic;

namespace Rajeshwari.Scoring.Tests
{
    /// <summary>In-memory storage with failure switches and call counts.</summary>
    internal sealed class FakeScoreStorage : IScoreStorage
    {
        public readonly Dictionary<string, int> Values = new Dictionary<string, int>(StringComparer.Ordinal);

        // While set, the matching operation throws this instance and does nothing else.
        public Exception LoadError;
        public Exception SaveError;
        public Exception FlushError;

        public int LoadCount { get; private set; }
        public int SaveCount { get; private set; }
        public int FlushCount { get; private set; }

        public bool TryLoad(string id, out int value)
        {
            LoadCount++;
            if (LoadError != null) throw LoadError;
            return Values.TryGetValue(id, out value);
        }

        public void Save(string id, int value)
        {
            SaveCount++;
            if (SaveError != null) throw SaveError;
            Values[id] = value;
        }

        public void Flush()
        {
            FlushCount++;
            if (FlushError != null) throw FlushError;
        }
    }
}
