using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    // Singleton so we can call it from anywhere easily
    public static ScoreManager Instance;

    [Header("UI Reference")]
    public TextMeshProUGUI scoreText;

    [Header("Scoring Thresholds (Pixels)")]
    // How many pixels must be cleared to count as "Medium" or "Big"?
    public int mediumThreshold = 50;
    public int bigThreshold = 100;

    // 1. Keep the actual variable PRIVATE (so it shows in Inspector but is safe)
    [SerializeField] private int currentScore = 0;

    // 2. Add this PUBLIC "Getter" property
    // This is what GameOverHandler will access: ScoreManager.Instance.Score
    public int Score
    {
        get { return currentScore; }
    }

    private void Awake()
    {
        // Set up the Singleton
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        // Reset score on game start
        currentScore = 0;
        UpdateUI();
    }

    // Call this function whenever sand is destroyed!
    public void AddScoreForClearing(int pixelCount)
    {
        int pointsToAdd = 0;

        // LOGIC: Check how big the clear was
        if (pixelCount >= bigThreshold)
        {
            // Big Block: 1000 - 1200
            pointsToAdd = Random.Range(1000, 1201);
            Debug.Log($"BIG CLEAR! ({pixelCount} pixels) -> +{pointsToAdd} pts");
        }
        else if (pixelCount >= mediumThreshold)
        {
            // Medium Block: 800 - 1000
            pointsToAdd = Random.Range(800, 1001);
            Debug.Log($"MEDIUM CLEAR! ({pixelCount} pixels) -> +{pointsToAdd} pts");
        }
        else
        {
            // Small Line: 600 - 700
            pointsToAdd = Random.Range(600, 701);
            Debug.Log($"SMALL CLEAR ({pixelCount} pixels) -> +{pointsToAdd} pts");
        }

        // Update Score
        currentScore += pointsToAdd;
        UpdateUI();
    }

    private void UpdateUI()
    {
        if (scoreText != null)
        {
            scoreText.text = currentScore.ToString();
        }
    }
}