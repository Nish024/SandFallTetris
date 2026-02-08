using System.Collections;
using UnityEngine;

public class GameOverHandler : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private GameObject dimBackground;
    [SerializeField] private GameObject gameOverPanel;

    public void ProcessGameOver(Tetromino offendingBlock)
    {
        StartCoroutine(GameOverSequence(offendingBlock));
    }

    private IEnumerator GameOverSequence(Tetromino block)
    {
        UnityEngine.Debug.Log("Game Over Sequence Started");

        // 1. Stop Game Logic
        GameManager.Instance.enabled = false;

        // 2. NEW: Turn the LINE Red (All dashed parts)
        SpriteRenderer[] lineParts = GetComponentsInChildren<SpriteRenderer>();
        foreach (SpriteRenderer sr in lineParts)
        {
            sr.color = Color.red;
        }
        // 3. Make the Block Visible (but keep original color)
        if (block != null)
        {
            SpriteRenderer[] blockSprites = block.GetComponentsInChildren<SpriteRenderer>();
            foreach (SpriteRenderer sr in blockSprites)
            {
                sr.enabled = true; // Show the block
                // sr.color = Color.red; // REMOVED: Keep original color
            }
        }

        // 4. Dramatic Pause
        yield return new WaitForSeconds(2f);

        // 5. Show UI
        if (dimBackground != null) dimBackground.SetActive(true);
        if (gameOverPanel != null) gameOverPanel.SetActive(true);
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().name
        );
    }
}