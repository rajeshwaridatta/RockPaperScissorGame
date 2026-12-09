namespace Rajeshwari.Scoring
{
    /// <summary>
    /// Describes one real change of a score. Published by <see cref="IScoreService.Changed"/>.
    /// </summary>
    public readonly struct ScoreChanged
    {
        /// <summary>Creates a change description.</summary>
        public ScoreChanged(string id, int previous, int current)
        {
            Id = id;
            Previous = previous;
            Current = current;
        }

        /// <summary>The score identifier that changed.</summary>
        public string Id { get; }

        /// <summary>The value before the change.</summary>
        public int Previous { get; }

        /// <summary>The value after the change. It is already stored when the event is published.</summary>
        public int Current { get; }
    }
}
