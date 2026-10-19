using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameOverManager : MonoBehaviour
{
    // Attributes

    [SerializeField] private UIMenuTransition transition;
    [SerializeField] private TextMeshProUGUI finalScoreText;
    [SerializeField] private TextMeshProUGUI highscoreText;
    private bool isGameOver = false;

    [SerializeField] private GameObject trophyIcon;
    [SerializeField] private TextMeshProUGUI newHighscoreText;
    [SerializeField] private UIRainbow highscoreRainbow;
    [SerializeField] private UIRainbow newHighscoreRainbow;
    [SerializeField] private AudioClip highscoreSound;

    [Header("Score Pulse Settings")]
    [Tooltip("UIPulse on Final Score (auto-detected if left empty).")]
    [SerializeField] private UIPulse finalScorePulse;
    [Tooltip("UIPulse on High Score (auto-detected if left empty).")]
    [SerializeField] private UIPulse highscorePulse;

    [SerializeField] private float normalPulseScale = 0.05f;
    [SerializeField] private float normalPulseSpeed = 5f;
    [SerializeField] private float highscorePulseScale = 0.14f;
    [SerializeField] private float highscorePulseSpeed = 8f;

    // Methods

    public void TriggerGameOver()
    {
        if (isGameOver) return;
        isGameOver = true;

        int finalScore = ScoreManager.instance.GetScore();
        int highscore = ScoreManager.instance.GetHighscore();
        bool isNewHighscore = ScoreManager.instance.CheckIsNewHighscore();

        if (finalScoreText != null)
        {
            finalScoreText.text = finalScore.ToString();
        }

        if (highscoreText != null)
        {
            highscoreText.text = highscore.ToString();
        }

        // --- APPLY PULSE TO BOTH FINAL SCORE AND HIGHSCORE ---
        float targetScale = isNewHighscore ? highscorePulseScale : normalPulseScale;
        float targetSpeed = isNewHighscore ? highscorePulseSpeed : normalPulseSpeed;

        SetupPulse(ref finalScorePulse, finalScoreText, targetScale, targetSpeed);
        SetupPulse(ref highscorePulse, highscoreText, targetScale, targetSpeed);

        if (isNewHighscore)
        {
            SaveSystem.SaveHighscore(finalScore);

            if (trophyIcon != null)
            {
                trophyIcon.SetActive(true);
            }

            if (newHighscoreText != null)
            {
                newHighscoreText.gameObject.SetActive(true);
            }

            if (highscoreRainbow != null)
            {
                highscoreRainbow.SetActive(true);
            }

            if (newHighscoreRainbow != null)
            {
                newHighscoreRainbow.SetActive(true);
            }
        }

        AudioManager.Instance.MuffleAudio(2.0f);
        transition.Show();
        StartCoroutine(SlowTime(highscoreSound, isNewHighscore));
    }

    private void SetupPulse(ref UIPulse pulse, TextMeshProUGUI text, float scale, float speed)
    {
        // Auto-find or add UIPulse if not assigned in Inspector
        if (pulse == null && text != null)
        {
            pulse = text.GetComponent<UIPulse>() ?? text.gameObject.AddComponent<UIPulse>();
        }

        if (pulse != null)
        {
            pulse.enabled = true;
            pulse.SetPulseParameters(scale, speed);
        }
    }

    private IEnumerator SlowTime(AudioClip highscoreSound, bool isNewHighscore)
    {
        float elapsed = 0;
        while (elapsed < 1.0f)
        {
            elapsed += Time.unscaledDeltaTime;
            Time.timeScale = Mathf.Lerp(1f, 0f, elapsed);
            yield return null;
        }
        Time.timeScale = 0f;

        if (AudioManager.Instance != null && highscoreSound != null && isNewHighscore)
        {
            AudioManager.Instance.PlaySFX(highscoreSound);
        }
    }

    public void RetryGame()
    {
        Time.timeScale = 1f;
        LoadingManager.Instance.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void BackToMenu()
    {
        Time.timeScale = 1f;
        LoadingManager.Instance.LoadScene("MainMenu");
    }
}