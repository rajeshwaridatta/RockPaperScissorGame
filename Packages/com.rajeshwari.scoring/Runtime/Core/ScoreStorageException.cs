using System;

namespace Rajeshwari.Scoring
{
    /// <summary>
    /// Thrown by <see cref="IScoreService"/> when its <see cref="IScoreStorage"/> fails to load, save or flush.
    /// </summary>
    /// <remarks>
    /// The original error is kept in <see cref="Exception.InnerException"/>. A storage implementation may throw
    /// this type itself; the service then passes it through unchanged instead of wrapping it again.
    /// </remarks>
    public sealed class ScoreStorageException : Exception
    {
        /// <summary>Creates the exception with a message.</summary>
        public ScoreStorageException(string message) : base(message)
        {
        }

        /// <summary>Creates the exception with a message and the original error.</summary>
        public ScoreStorageException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }
}
