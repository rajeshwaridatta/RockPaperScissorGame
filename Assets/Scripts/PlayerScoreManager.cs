using System;
using Rajeshwari.Scoring;
using Rajeshwari.Scoring.UnityIntegration;
using UnityEngine;

// The values shown to the player, published together after a round.
public readonly struct ScoreStats
{
    public ScoreStats(int currentStreak, int bestStreak, int lifetimeWins)
    {
        CurrentStreak = currentStreak;
        BestStreak = bestStreak;
        LifetimeWins = lifetimeWins;
    }

    public int CurrentStreak { get; }
    public int BestStreak { get; }
    public int LifetimeWins { get; }
}

// Composition root for scoring: holds the RPS score rules, connects them to the scoring package and keeps the
// game-facing API that GameManager and the score UI use.
public class PlayerScoreManager : Singleton<PlayerScoreManager>, IScoreManager
{
    private const string CurrentStreakId = "current_streak";
    private const string BestStreakId = "best_streak";
    private const string LifetimeWinsId = "lifetime_wins";
    public static event Action<ScoreStats> OnStatsChanged;

    // Created on first use, so it does not depend on script execution order.
    private IScoreService scores;
    private IScoreService Scores => scores ??= new ScoreService(new PlayerPrefsScoreStorage(MapKey));

    // The current streak keeps the key used before the package, so existing saves are still read.
    private static string MapKey(string id) =>
        id == CurrentStreakId ? Constants.Playerpref_ScoreKey : PlayerPrefsScoreStorage.DefaultKeyPrefix + id;

    private void Start()
    {
        // Seeds Best Streak from a streak saved before Best Streak existed.
        if (TrySyncBestStreak()) FlushScores();

        if (!TryGetStats(out ScoreStats stats)) return;
        Debug.Log("current " + stats.CurrentStreak);
        Notify(stats);
    }

    // A win. Each score is saved separately, so one failure does not block the others.
    public void AddScore()
    {
        bool streakAdded = TryAddOne(CurrentStreakId, out int streak);
        if (streakAdded) Debug.Log("current score " + streak);
        bool winAdded = TryAddOne(LifetimeWinsId, out _);
        bool bestRaised = TrySyncBestStreak();

        if (streakAdded || winAdded || bestRaised) FinishRound();
    }

    // A loss. Only the current streak is reset.
    public void ResetScore()
    {
        // Record the streak as best first, in case an earlier attempt to do so failed.
        bool bestRaised = TrySyncBestStreak();
        bool streakReset = TryResetStreak();

        if (bestRaised || streakReset) FinishRound();
    }

    // The current streak; 0 if it cannot be loaded.
    public int GetScore() => TryRead(CurrentStreakId, out int score) ? score : 0;

    // False if a value cannot be loaded. Saved data is not overwritten and the next call retries.
    public bool TryGetStats(out ScoreStats stats)
    {
        if (TryRead(CurrentStreakId, out int current) &&
            TryRead(BestStreakId, out int best) &&
            TryRead(LifetimeWinsId, out int wins))
        {
            stats = new ScoreStats(current, best, wins);
            return true;
        }

        stats = default;
        return false;
    }

    private void OnApplicationPause(bool paused)
    {
        if (paused) FlushScores();
    }

    private void OnApplicationQuit() => FlushScores();

    // One flush and one notification, after all of a round's changes.
    private void FinishRound()
    {
        FlushScores();
        if (TryGetStats(out ScoreStats stats)) Notify(stats);
    }

    private bool TryRead(string id, out int value)
    {
        try
        {
            value = Scores.Get(id);
            return true;
        }
        catch (ScoreStorageException e)
        {
            Debug.LogError($"Score '{id}' could not be loaded: {e}", this);
            value = 0;
            return false;
        }
    }

    private bool TryAddOne(string id, out int value)
    {
        try
        {
            value = Scores.Add(id, 1);
            return true;
        }
        catch (ScoreStorageException e)
        {
            Debug.LogError($"Score '{id}' was not increased: {e}", this);
            value = 0;
            return false;
        }
    }

    private bool TryResetStreak()
    {
        try
        {
            Scores.Reset(CurrentStreakId);
            return true;
        }
        catch (ScoreStorageException e)
        {
            Debug.LogError($"Score '{CurrentStreakId}' was not reset: {e}", this);
            return false;
        }
    }

    // Raises Best Streak to the current streak when it is lower. Returns true if it was raised.
    private bool TrySyncBestStreak()
    {
        try
        {
            int current = Scores.Get(CurrentStreakId);
            if (current <= Scores.Get(BestStreakId)) return false;

            Scores.Set(BestStreakId, current);
            return true;
        }
        catch (ScoreStorageException e)
        {
            Debug.LogError($"Score '{BestStreakId}' was not updated: {e}", this);
            return false;
        }
    }

    // Kept separate from changing the scores: if only the flush fails, the new values stay valid and the
    // next change, pause or quit flushes again. The changes themselves are never repeated.
    private void FlushScores()
    {
        // Nothing to flush if this instance never used the service (for example a destroyed duplicate).
        if (scores == null) return;
        try
        {
            scores.Flush();
        }
        catch (ScoreStorageException e)
        {
            Debug.LogError($"Scores are not yet written to disk: {e}", this);
        }
    }

    // An exception from a UI subscriber is logged instead of propagating, so GameManager still raises
    // OnGameOver. Handlers after the failing one are skipped.
    private void Notify(ScoreStats stats)
    {
        try
        {
            OnStatsChanged?.Invoke(stats);
        }
        catch (Exception e)
        {
            Debug.LogException(e, this);
        }
    }
}
