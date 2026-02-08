using UnityEngine;

public class TiltController : MonoBehaviour
{
    [Header("Configuration")]
    public float smoothSpeed = 5f; 

    [Header("Positions (Copy from Inspector)")]
    public Vector3 centerPos;
    public Vector3 leftPos;  
    public Vector3 rightPos; 

    [Header("Rotations (in Degrees)")]
    public Vector3 centerRot = Vector3.zero;
    public Vector3 leftRot = new Vector3(0, 0, 9);
    public Vector3 rightRot = new Vector3(0, 0, 351);

    [Header("Cooldown Settings")]
    public float tiltCooldown = 3.0f; // 3 Seconds wait
    public UnityEngine.UI.RawImage leftArrowVisual;  // Drag your UI Arrow here
    public UnityEngine.UI.RawImage rightArrowVisual; // Drag your UI Arrow here

    private float lastTiltTime = -99f; // Time when we released the key

    // Internal targets
    private Vector3 targetPos;
    private Quaternion targetRot;
    private float targetBias = 0f; 

    private void Start()
    {
        // Start at Center
        targetPos = centerPos;
        targetRot = Quaternion.Euler(centerRot);
    }

    private void Update()
    {
        HandleInput();
        ApplyMovement();
        UpdatePhysics();
    }

    private void HandleInput()
    {
        // 1. CHECK COOLDOWN
        float timeSinceLastTilt = Time.time - lastTiltTime;
        bool onCooldown = timeSinceLastTilt < tiltCooldown;

        // Update UI transparency based on cooldown
        float alpha = onCooldown ? 0.5f : 1.0f;
        if (leftArrowVisual) SetAlpha(leftArrowVisual, alpha);
        if (rightArrowVisual) SetAlpha(rightArrowVisual, alpha);

        // If cooling down, force center and RETURN
        if (onCooldown)
        {
            targetPos = centerPos;
            targetRot = Quaternion.Euler(centerRot);
            targetBias = 0f;
            return;
        }

        // 2. NORMAL INPUT
        if (Input.GetKey(KeyCode.A))
        {
            targetPos = leftPos;
            targetRot = Quaternion.Euler(leftRot);
            targetBias = -0.5f;
        }
        else if (Input.GetKey(KeyCode.D))
        {
            targetPos = rightPos;
            targetRot = Quaternion.Euler(rightRot);
            targetBias = 0.5f;
        }
        else
        {
            // If we WERE pressing a key last frame, but not anymore, start the timer!
            if (targetBias != 0f)
            {
                lastTiltTime = Time.time; // Start the 3-second timer NOW
            }

            targetPos = centerPos;
            targetRot = Quaternion.Euler(centerRot);
            targetBias = 0f;
        }
    }
    private void SetAlpha(UnityEngine.UI.RawImage img, float a)
    {
        Color c = img.color;
        c.a = a;
        img.color = c;
    }

    private void ApplyMovement()
    {
        // Smoothly move Position
        transform.localPosition = Vector3.Lerp(transform.localPosition, targetPos, Time.deltaTime * smoothSpeed);

        // Smoothly rotate Rotation
        transform.localRotation = Quaternion.Lerp(transform.localRotation, targetRot, Time.deltaTime * smoothSpeed);
    }

    private void UpdatePhysics()
    {
        // Smoothly update the Sand Bias so physics doesn't snap instantly
        // We access the static variable we created earlier in SandSimulation
        SandSimulation.TiltBias = Mathf.Lerp(SandSimulation.TiltBias, targetBias, Time.deltaTime * smoothSpeed);
    }
}