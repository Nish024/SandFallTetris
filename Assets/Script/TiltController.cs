using UnityEngine;
using UnityEngine.UI; // Needed for RawImage

public class TiltController : MonoBehaviour
{
    [Header("Settings")]
    public float smoothSpeed = 5f;
    public float tiltAngle = 9f;
    public float cooldownTime = 5f; // 5 Seconds wait

    [Header("Positions")]
    public Vector3 centerPos;
    public Vector3 leftPos;
    public Vector3 rightPos;

    [Header("Visuals")]
    public RawImage leftArrow;
    public RawImage rightArrow;

    // Internal state
    private float targetRotationZ = 0f;
    private Vector3 targetPosition;
    private float currentCooldown = 0f;
    private bool wasPressing = false; // Tracks if we were just holding a key

    void Start()
    {
        targetPosition = centerPos;
    }

    void Update()
    {
        // 1. Handle Cooldown Timer
        if (currentCooldown > 0)
        {
            currentCooldown -= Time.deltaTime;

            // Visuals: Both DIM to show "Locked"
            SetArrowAlpha(0.2f, 0.2f);

            // Physics: Force return to center during cooldown
            targetRotationZ = 0f;
            targetPosition = centerPos;

            // Update Physics Bias to 0 (Center)
            SandSimulation.TiltBias = Mathf.Lerp(SandSimulation.TiltBias, 0f, Time.deltaTime * 5f);

            // Apply movement and EXIT (Ignore Input)
            ApplyTransform();
            return;
        }

        // 2. Handle Input (Only if Cooldown is 0)
        HandleInput();
        ApplyTransform();
    }

    void HandleInput()
    {
        float sandBias = 0f;

        if (Input.GetKey(KeyCode.A))
        {
            // TILT LEFT
            targetRotationZ = tiltAngle;
            targetPosition = leftPos;
            sandBias = -0.8f;

            // Visuals: Left Bright, Right Dim (Locked)
            SetArrowAlpha(1f, 0.2f);

            wasPressing = true;
        }
        else if (Input.GetKey(KeyCode.D))
        {
            // TILT RIGHT
            targetRotationZ = -tiltAngle;
            targetPosition = rightPos;
            sandBias = 0.8f;

            // Visuals: Right Bright, Left Dim (Locked)
            SetArrowAlpha(0.2f, 1f);

            wasPressing = true;
        }
        else
        {
            // NO INPUT (Released)
            targetRotationZ = 0f;
            targetPosition = centerPos;
            sandBias = 0f;

            // Did we JUST release the key? If so, START COOLDOWN.
            if (wasPressing)
            {
                currentCooldown = cooldownTime;
                wasPressing = false;
            }
            else
            {
                // Idle / Ready State: Both Bright (Available)
                SetArrowAlpha(1f, 1f);
            }
        }

        // Update Sand Physics
        SandSimulation.TiltBias = Mathf.Lerp(SandSimulation.TiltBias, sandBias, Time.deltaTime * 5f);
    }

    void ApplyTransform()
    {
        // Smooth Rotation
        Quaternion targetRot = Quaternion.Euler(0, 0, targetRotationZ);
        transform.localRotation = Quaternion.Lerp(transform.localRotation, targetRot, Time.deltaTime * smoothSpeed);

        // Smooth Position
        transform.localPosition = Vector3.Lerp(transform.localPosition, targetPosition, Time.deltaTime * smoothSpeed);
    }

    // Helper to set opacity
    void SetArrowAlpha(float leftAlpha, float rightAlpha)
    {
        if (leftArrow)
        {
            Color c = leftArrow.color;
            c.a = leftAlpha;
            leftArrow.color = c;
        }

        if (rightArrow)
        {
            Color c = rightArrow.color;
            c.a = rightAlpha;
            rightArrow.color = c;
        }
    }
}