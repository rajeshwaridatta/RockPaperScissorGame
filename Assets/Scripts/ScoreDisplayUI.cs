using TMPro;
using UnityEngine;

// Shows the three score values. Used by both the main menu and the game screen; it holds no scoring rules.
// Known temporary limitation: on the game screen the values change when the round resolves, shortly before the
// bot's choice is drawn, so they reveal the result early.
public class ScoreDisplayUI : MonoBehaviour
{
    [SerializeField] private TMP_Text currentStreakText;
    [SerializeField] private TMP_Text bestStreakText;
    [SerializeField] private TMP_Text lifetimeWinsText;

    private void OnEnable()
    {
        PlayerScoreManager.OnStatsChanged += Show;
        Refresh();
    }

    // Covers the first load, where OnEnable can run before the score manager's Awake.
    private void Start()
    {
        if (currentStreakText == null || bestStreakText == null || lifetimeWinsText == null)
            Debug.LogWarning("ScoreDisplayUI: not every score text is assigned.", this);
        if (PlayerScoreManager.Instance == null)
            Debug.LogWarning("ScoreDisplayUI: no PlayerScoreManager. Start Play Mode from MainMenu.", this);

        Refresh();
    }

    private void OnDisable() => PlayerScoreManager.OnStatsChanged -= Show;

    private void Refresh()
    {
        if (PlayerScoreManager.Instance != null && PlayerScoreManager.Instance.TryGetStats(out ScoreStats stats))
            Show(stats);
    }

    private void Show(ScoreStats stats)
    {
        SetText(currentStreakText, stats.CurrentStreak);
        SetText(bestStreakText, stats.BestStreak);
        SetText(lifetimeWinsText, stats.LifetimeWins);
    }

    private static void SetText(TMP_Text label, int value)
    {
        if (label != null) label.text = value.ToString();
    }
}
