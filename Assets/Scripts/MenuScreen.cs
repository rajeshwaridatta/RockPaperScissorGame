using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class MenuScreen : MonoBehaviour
{
    [SerializeField] private Button play;
    [SerializeField] private TMP_Text scoreText;
    private void Start()
    {
        ShowCurrentScore();

        if (play != null)
        {
            play.onClick.RemoveAllListeners();
            play.onClick.AddListener(SceneController.Instance.ReloadGameScene);
        }

    }
    private void OnEnable()
    {
        PlayerScoreManager.OnScoreUpdated += ShowScore;
        ShowCurrentScore();
    }
    private void OnDisable() => PlayerScoreManager.OnScoreUpdated -= ShowScore;

    // Reads a score loaded before this screen existed; a later load arrives through OnScoreUpdated.
    private void ShowCurrentScore()
    {
        if (PlayerScoreManager.Instance != null) ShowScore(PlayerScoreManager.Instance.GetScore());
    }
    private void ShowScore(int score)
    {
        scoreText.text = score.ToString();
    }

}
