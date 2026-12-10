using System;
using System.Collections.Generic;
using UnityEngine;

namespace Rajeshwari.Scoring.UnityIntegration
{
    /// <summary>
    /// Stores scores in Unity <see cref="PlayerPrefs"/>.
    /// </summary>
    /// <remarks>
    /// <para><b>Key mapping:</b> by default the key for an id is <c>"score." + id</c>. Pass a function to the
    /// constructor to choose other keys, for example to keep keys that already exist in saved games. The function
    /// is called at most once per id: the first result is remembered and used for the lifetime of this adapter, so
    /// an id can never move to a different key.</para>
    /// <para><b>Collision protection (session level):</b> if two different ids map to the same key, the second
    /// one is rejected with <see cref="ScoreStorageException"/>, because they would silently share one value.
    /// This only covers ids used during this adapter's lifetime. It cannot detect collisions with keys written by
    /// other code, or between ids that have not been used yet; avoiding those is the caller's responsibility.</para>
    /// <para><b>Save versus Flush:</b> <see cref="Save"/> only calls <see cref="PlayerPrefs.SetInt"/>, which keeps
    /// the value in memory. <see cref="Flush"/> calls <see cref="PlayerPrefs.Save"/> to write to disk. Nothing is
    /// flushed automatically, so values saved but not flushed can be lost if the app is killed.</para>
    /// <para><b>Limitations:</b> main thread only, not thread-safe. PlayerPrefs cannot report a key that holds a
    /// different type; such a key reads as 0. Errors thrown by PlayerPrefs itself are not caught here;
    /// <see cref="ScoreService"/> wraps them in <see cref="ScoreStorageException"/>. Use one adapter per
    /// <see cref="ScoreService"/>.</para>
    /// </remarks>
    public sealed class PlayerPrefsScoreStorage : IScoreStorage
    {
        /// <summary>The prefix of the default key mapping: <c>"score." + id</c>.</summary>
        public const string DefaultKeyPrefix = "score.";

        private readonly Func<string, string> keyForId;
        private readonly Dictionary<string, string> keyById = new Dictionary<string, string>(StringComparer.Ordinal);
        private readonly Dictionary<string, string> idByKey = new Dictionary<string, string>(StringComparer.Ordinal);

        /// <summary>Creates the adapter.</summary>
        /// <param name="keyForId">
        /// Optional custom mapping from score id to PlayerPrefs key. Null uses <c>"score." + id</c>. It must return
        /// a non-empty key, and two ids must not return the same key.
        /// </param>
        public PlayerPrefsScoreStorage(Func<string, string> keyForId = null)
        {
            this.keyForId = keyForId;
        }

        /// <inheritdoc />
        /// <exception cref="ArgumentException">The id is null, empty or whitespace.</exception>
        /// <exception cref="ScoreStorageException">The key mapping failed, returned an invalid key, or collided with another id.</exception>
        public bool TryLoad(string id, out int value)
        {
            string key = ResolveKey(id);
            if (!PlayerPrefs.HasKey(key))
            {
                value = 0;
                return false;
            }

            value = PlayerPrefs.GetInt(key);
            return true;
        }

        /// <inheritdoc />
        /// <exception cref="ArgumentException">The id is null, empty or whitespace.</exception>
        /// <exception cref="ScoreStorageException">The key mapping failed, returned an invalid key, or collided with another id.</exception>
        public void Save(string id, int value) => PlayerPrefs.SetInt(ResolveKey(id), value);

        /// <inheritdoc />
        public void Flush() => PlayerPrefs.Save();

        private string ResolveKey(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                throw new ArgumentException("Score id must not be null, empty or whitespace.", nameof(id));

            if (keyById.TryGetValue(id, out string known)) return known;

            string key;
            if (keyForId == null)
            {
                key = DefaultKeyPrefix + id;
            }
            else
            {
                try
                {
                    key = keyForId(id);
                }
                catch (Exception e)
                {
                    throw new ScoreStorageException($"The key mapping failed for score '{id}'.", e);
                }
            }

            if (string.IsNullOrWhiteSpace(key))
                throw new ScoreStorageException($"The key mapping returned a null, empty or whitespace key for score '{id}'.");

            if (idByKey.TryGetValue(key, out string owner))
                throw new ScoreStorageException($"Scores '{owner}' and '{id}' map to the same PlayerPrefs key '{key}'.");

            // Remember only after every check passed, so a rejected id leaves no trace.
            keyById[id] = key;
            idByKey[key] = id;
            return key;
        }
    }
}
