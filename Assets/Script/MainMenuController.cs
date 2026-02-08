using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Slider difficultySlider;
    [SerializeField] private RectTransform rollerContent;
    [SerializeField] private TextMeshProUGUI[] difficultyTexts;

    [SerializeField] private RawImage circleImage;
    [SerializeField] private Image playButtonImage;
    [SerializeField] private Image sliderFillImage;

    [Header("Scene Settings")]
    [SerializeField] private string gameSceneName = "Main";

    [Header("Wheel Settings")]
    public float animationSpeed = 5f;
    public float spacing = 120f; // Distance between items
    public float rotationAngle = 60f;

    [Header("Colors")]
    public Color easyColor = Color.green;
    public Color mediumColor = new Color(1f, 0.64f, 0f);
    public Color hardColor = Color.red;

    // --- MISSING VARIABLES ADDED HERE ---
    private float currentScrollValue;
    private float targetY;
    private float itemHeight;
    // ------------------------------------

    private void Start()
    {
        // 1. AUTO-CALIBRATE SPACING
        // Calculate the height difference between the first two items
        if (difficultyTexts.Length > 1)
        {
            float firstY = difficultyTexts[0].rectTransform.anchoredPosition.y;
            float secondY = difficultyTexts[1].rectTransform.anchoredPosition.y;
            itemHeight = Mathf.Abs(firstY - secondY);
        }

        // Safety check if calculation failed
        if (itemHeight < 1f) itemHeight = 150f;

        // 2. Initialize Logic
        // We use RoundToInt so it snaps to the integer immediately
        int startingDifficulty = (int)GameSettings.CurrentDifficulty;
        difficultySlider.value = startingDifficulty;
        currentScrollValue = startingDifficulty;

        UpdateWheel(currentScrollValue);
        UpdateColors(startingDifficulty);

        difficultySlider.onValueChanged.AddListener(OnSliderChanged);
    }

    private void Update()
    {
        // Smoothly interpolate current scroll to the slider's target value
        float targetValue = difficultySlider.value;
        currentScrollValue = Mathf.Lerp(currentScrollValue, targetValue, Time.deltaTime * animationSpeed);

        UpdateWheel(currentScrollValue);
    }

    private void UpdateWheel(float scrollPos)
    {
        for (int i = 0; i < difficultyTexts.Length; i++)
        {
            RectTransform child = difficultyTexts[i].rectTransform;

            // Calculate "Distance" from the center selection
            float dist = i - scrollPos;

            // 1. POSITION Y
            float newY = dist * -spacing;
            child.anchoredPosition = new Vector2(0, newY);

            // 2. ROTATION X
            float newAngle = dist * rotationAngle;
            child.localRotation = Quaternion.Euler(newAngle, 0, 0);

            // 3. FADE / SCALE
            float absDist = Mathf.Abs(dist);
            float scale = Mathf.Clamp(1f - (absDist * 0.3f), 0.5f, 1f);
            child.localScale = Vector3.one * scale;

            float alpha = Mathf.Clamp(1f - (absDist * 0.8f), 0.0f, 1f);
            Color c = difficultyTexts[i].color;
            c.a = alpha;
            difficultyTexts[i].color = c;
        }
    }

    private void OnSliderChanged(float value)
    {
        // THE FIX: Round to Int so 0.6 becomes 1 (Medium)
        GameSettings.CurrentDifficulty = (Difficulty)Mathf.RoundToInt(value);

        UpdateColors(value);
    }

    private void UpdateColors(float value)
    {
        Color targetColor = easyColor;
        // Also round here for color switching
        int step = Mathf.RoundToInt(value);

        switch (step)
        {
            case 0: targetColor = easyColor; break;
            case 1: targetColor = mediumColor; break;
            case 2: targetColor = hardColor; break;
        }

        if (circleImage != null) circleImage.color = targetColor;
        if (playButtonImage != null) playButtonImage.color = targetColor;
        if (sliderFillImage != null) sliderFillImage.color = targetColor;
    }

    public void OnPlayButtonPressed()
    {
        SceneManager.LoadScene(gameSceneName);
    }
}