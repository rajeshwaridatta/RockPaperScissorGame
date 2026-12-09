using System;

namespace Rajeshwari.Scoring
{
    /// <summary>
    /// Generic named integer scores with change events. Game and UI code should depend on this interface.
    /// </summary>
    /// <remarks>
    /// <para>Identifiers are case-sensitive strings chosen by the game. A null, empty or whitespace identifier
    /// throws <see cref="ArgumentException"/>. Negative values are allowed; limits such as "never below zero"
    /// are game rules.</para>
    /// <para><b>Storage failures</b> throw <see cref="ScoreStorageException"/>. After a failure the in-memory
    /// value is unchanged and no event is published.</para>
    /// <para><b>Limitations:</b> main thread only, not thread-safe. Use one service per storage, because
    /// values are cached. Updating several scores is not atomic: each score is saved on its own, so a failure
    /// part-way leaves the earlier updates applied.</para>
    /// </remarks>
    public interface IScoreService
    {
        /// <summary>
        /// Raised after a score has really changed and the new value was handed to the storage.
        /// </summary>
        /// <remarks>
        /// The new value is already stored and readable when handlers run. If a handler throws, the score
        /// stays correct, but the exception reaches the caller of <see cref="Set"/>, <see cref="Add"/> or
        /// <see cref="Reset"/> and handlers after it are skipped.
        /// </remarks>
        event Action<ScoreChanged> Changed;

        /// <summary>Returns the score, loading it from storage on first use. A score never saved is 0.</summary>
        /// <exception cref="ArgumentException">The id is null, empty or whitespace.</exception>
        /// <exception cref="ScoreStorageException">Loading failed. Nothing is cached, so a later call retries.</exception>
        int Get(string id);

        /// <summary>Sets the score. Nothing is saved and no event is raised if the value is unchanged.</summary>
        /// <exception cref="ArgumentException">The id is null, empty or whitespace.</exception>
        /// <exception cref="ScoreStorageException">Loading or saving failed.</exception>
        void Set(string id, int value);

        /// <summary>
        /// Adds <paramref name="amount"/> (which may be negative) and returns the new value. The result is
        /// clamped to <see cref="int.MinValue"/> and <see cref="int.MaxValue"/> instead of wrapping around.
        /// </summary>
        /// <returns>The value after the call; unchanged if <paramref name="amount"/> is 0 or the score is already at the limit.</returns>
        /// <exception cref="ArgumentException">The id is null, empty or whitespace.</exception>
        /// <exception cref="ScoreStorageException">Loading or saving failed.</exception>
        int Add(string id, int amount);

        /// <summary>Sets the score to 0. Equivalent to <c>Set(id, 0)</c>.</summary>
        /// <exception cref="ArgumentException">The id is null, empty or whitespace.</exception>
        /// <exception cref="ScoreStorageException">Loading or saving failed.</exception>
        void Reset(string id);

        /// <summary>
        /// Asks the storage to make all saved values durable. Saved values that were not flushed can be lost
        /// if the app is killed. Call it after a batch of changes and when the app is paused.
        /// </summary>
        /// <exception cref="ScoreStorageException">Flushing failed. Values stay in memory; call again to retry.</exception>
        void Flush();
    }
}
