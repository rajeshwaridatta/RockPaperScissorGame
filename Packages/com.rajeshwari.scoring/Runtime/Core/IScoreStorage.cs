namespace Rajeshwari.Scoring
{
    /// <summary>
    /// Persistence boundary for <see cref="ScoreService"/>. Implement it to store scores in any backend.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>Save versus Flush:</b> <see cref="Save"/> hands a value to the storage; it does not promise the value
    /// is durable. Only <see cref="Flush"/> does. A value saved but not flushed can be lost if the app is killed.
    /// </para>
    /// <para>
    /// Implementations signal failure by throwing. <see cref="ScoreService"/> wraps any exception that is not
    /// already a <see cref="ScoreStorageException"/>. Implementations are used from one thread only (the Unity
    /// main thread) and need no locking.
    /// </para>
    /// <para>
    /// The service always passes a non-null, non-whitespace id. Mapping ids to backend keys is the
    /// implementation's job, and making sure two ids never share a key is the caller's responsibility
    /// unless the implementation documents that it checks.
    /// </para>
    /// </remarks>
    public interface IScoreStorage
    {
        /// <summary>Reads a stored score.</summary>
        /// <param name="id">The score identifier.</param>
        /// <param name="value">The stored value when found; otherwise 0.</param>
        /// <returns>
        /// <c>true</c> if a value was stored; <c>false</c> if nothing was stored for this id (not an error).
        /// Throw to report a real failure, so that the service does not mistake it for "no value".
        /// </returns>
        bool TryLoad(string id, out int value);

        /// <summary>Hands a value to the storage. It may stay in memory until <see cref="Flush"/>.</summary>
        void Save(string id, int value);

        /// <summary>Makes every saved value durable. Storages with no buffering may do nothing.</summary>
        void Flush();
    }
}
