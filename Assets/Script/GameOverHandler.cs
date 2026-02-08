using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameOverHandler : MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField] private GameObject dimBackground;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private TextMeshProUGUI finalScoreText;

    [Header("Scene Objects")]
    [SerializeField] private GameObject limitLineObject;

    public void ProcessGameOver(Tetromino offendingBlock)
    {
        gameObject.SetActive(true);
        StartCoroutine(GameOverSequence(offendingBlock));
    }

    private IEnumerator GameOverSequence(Tetromino block)
    {
        // 1. Stop the game loop
        if (GameManager.Instance != null)
            GameManager.Instance.enabled = false;

        // 2. Turn the Limit Line Red
        if (limitLineObject != null)
        {
            SpriteRenderer[] lineRenderers = limitLineObject.GetComponentsInChildren<SpriteRenderer>();
            foreach (SpriteRenderer sr in lineRenderers)
            {
                sr.color = Color.red;
            }
        }

        // 3. Show the block that caused the game over
        if (block != null)
        {
            SpriteRenderer[] blockSprites = block.GetComponentsInChildren<SpriteRenderer>();
            foreach (SpriteRenderer sr in blockSprites)
            {
                sr.enabled = true;
            }
        }

        // 4. Dramatic Pause
        yield return new WaitForSeconds(2f);

        // 5. Update and Show Score
        if (ScoreManager.Instance != null && finalScoreText != null)
        {
            finalScoreText.text = ScoreManager.Instance.Score.ToString();
        }

        // 6. Reveal UI
        if (dimBackground != null) dimBackground.SetActive(true);
        if (gameOverPanel != null) gameOverPanel.SetActive(true);
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}