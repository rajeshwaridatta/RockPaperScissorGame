using System;
using System.Collections.Generic;

namespace Rajeshwari.Scoring
{
    /// <summary>
    /// Default <see cref="IScoreService"/>: validates input, caches values, clamps overflow and publishes events.
    /// </summary>
    /// <remarks>
    /// <para>Scores load lazily from the <see cref="IScoreStorage"/> on first access, so there is no
    /// initialization step. Only successfully loaded values are cached. A score that was never stored counts as
    /// a successful load of 0; a storage error does not, so a failed load never overwrites saved data.</para>
    /// <para>The service assumes it is the only writer of its storage: create one per storage. It is not
    /// thread-safe and must be used from one thread (the Unity main thread).</para>
    /// <para>Each score is saved independently, so updating several scores is not atomic.</para>
    /// </remarks>
    public sealed class ScoreService : IScoreService
    {
        private readonly IScoreStorage storage;
        private readonly Dictionary<string, int> cache = new Dictionary<string, int>(StringComparer.Ordinal);

        /// <inheritdoc />
        public event Action<ScoreChanged> Changed;

        /// <summary>Creates a service over the given storage.</summary>
        /// <exception cref="ArgumentNullException"><paramref name="storage"/> is null.</exception>
        public ScoreService(IScoreStorage storage)
        {
            this.storage = storage ?? throw new ArgumentNullException(nameof(storage));
        }

        /// <inheritdoc />
        public int Get(string id)
        {
            ValidateId(id);
            return GetCached(id);
        }

        /// <inheritdoc />
        public void Set(string id, int value)
        {
            ValidateId(id);
            int previous = GetCached(id);
            if (previous == value) return;
            Commit(id, previous, value);
        }

        /// <inheritdoc />
        public int Add(string id, int amount)
        {
            ValidateId(id);
            int previous = GetCached(id);

            // long holds the sum of any two ints exactly, so clamping below cannot be skipped by wrap-around.
            long sum = (long)previous + amount;
            int current = sum > int.MaxValue ? int.MaxValue : sum < int.MinValue ? int.MinValue : (int)sum;

            if (current == previous) return previous;
            Commit(id, previous, current);
            return current;
        }

        /// <inheritdoc />
        public void Reset(string id) => Set(id, 0);

        /// <inheritdoc />
        public void Flush()
        {
            try
            {
                storage.Flush();
            }
            catch (ScoreStorageException)
            {
                throw;
            }
            catch (Exception e)
            {
                throw new ScoreStorageException("Flushing scores failed.", e);
            }
        }

        private int GetCached(string id)
        {
            if (cache.TryGetValue(id, out int cached)) return cached;

            int value;
            try
            {
                // "Nothing stored" (false) is a normal first run: the score is 0.
                if (!storage.TryLoad(id, out value)) value = 0;
            }
            catch (ScoreStorageException)
            {
                throw;
            }
            catch (Exception e)
            {
                throw new ScoreStorageException($"Loading score '{id}' failed.", e);
            }

            cache[id] = value;
            return value;
        }

        // Saves first, then updates the cache, then publishes. A failed save therefore leaves the cache untouched
        // and raises nothing. The new value is already readable when handlers run.
        private void Commit(string id, int previous, int current)
        {
            try
            {
                storage.Save(id, current);
            }
            catch (ScoreStorageException)
            {
                throw;
            }
            catch (Exception e)
            {
                throw new ScoreStorageException($"Saving score '{id}' failed.", e);
            }

            cache[id] = current;
            Changed?.Invoke(new ScoreChanged(id, previous, current));
        }

        private static void ValidateId(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                throw new ArgumentException("Score id must not be null, empty or whitespace.", nameof(id));
        }
    }
}
