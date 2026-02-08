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
    public float rotationAngle = 60f; // How much they tilt (try 60 or 90)

    [Header("Colors")]
    public Color easyColor = Color.green;
    public Color mediumColor = new Color(1f, 0.64f, 0f);
    public Color hardColor = Color.red;

    private float currentScrollValue; // The smooth floating value (0.0 to 2.0)

    private void Start()
    {
        // Initialize immediately
        currentScrollValue = difficultySlider.value;
        UpdateWheel(currentScrollValue);
        UpdateColors(difficultySlider.value);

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
            // If scrollPos is 0 (Easy) and i is 0 (Easy), dist is 0.
            // If scrollPos is 0 (Easy) and i is 1 (Medium), dist is 1.
            float dist = i - scrollPos;

            // 1. POSITION Y
            // Move up/down based on distance
            // We multiply by -1 so "Higher" index (Medium) appears "Below" Easy
            float newY = dist * -spacing;
            child.anchoredPosition = new Vector2(0, newY);

            // 2. ROTATION X (The Drum Effect)
            // Rotate based on distance
            float newAngle = dist * rotationAngle;
            child.localRotation = Quaternion.Euler(newAngle, 0, 0);

            // 3. FADE / SCALE
            // If perfectly centered (dist 0), scale is 1. As it moves away, shrink it.
            float absDist = Mathf.Abs(dist);
            float scale = Mathf.Clamp(1f - (absDist * 0.3f), 0.5f, 1f);
            child.localScale = Vector3.one * scale;

            // Fade alpha
            float alpha = Mathf.Clamp(1f - (absDist * 0.8f), 0.0f, 1f);
            Color c = difficultyTexts[i].color;
            c.a = alpha;
            difficultyTexts[i].color = c;
        }
    }

    private void OnSliderChanged(float value)
    {
        GameSettings.CurrentDifficulty = (Difficulty)value;
        UpdateColors(value);
    }

    private void UpdateColors(float value)
    {
        Color targetColor = easyColor;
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