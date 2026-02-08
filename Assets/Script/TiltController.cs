using UnityEngine;

public class TiltController : MonoBehaviour
{
    [Header("Settings")]
    public float smoothSpeed = 5f;
    public float tiltAngle = 9f; // How far we rotate (e.g. 9 degrees)

    // These should be your specific values from the Inspector
    [Header("Positions")]
    public Vector3 centerPos;
    public Vector3 leftPos;
    public Vector3 rightPos;

    [Header("Visuals")]
    public UnityEngine.UI.RawImage leftArrow;
    public UnityEngine.UI.RawImage rightArrow;

    // Internal state
    private float targetRotationZ = 0f;
    private Vector3 targetPosition;

    void Start()
    {
        targetPosition = centerPos;
    }

    void Update()
    {
        HandleInput();
        ApplyTransform();
    }

    void HandleInput()
    {
        // 1. Reset everything
        targetRotationZ = 0f;
        targetPosition = centerPos;
        float sandBias = 0f; // 0 = Down, -1 = Left, +1 = Right

        // 2. Check Input
        if (Input.GetKey(KeyCode.A))
        {
            targetRotationZ = tiltAngle;  // Positive Z = Rotate CCW (Left side down)
            targetPosition = leftPos;
            sandBias = -0.8f; // Strong push to LEFT
            if (leftArrow) leftArrow.color = new Color(1, 1, 1, 1f);
        }
        else if (Input.GetKey(KeyCode.D))
        {
            targetRotationZ = -tiltAngle; // Negative Z = Rotate CW (Right side down)
            targetPosition = rightPos;
            sandBias = 0.8f; // Strong push to RIGHT
            if (rightArrow) rightArrow.color = new Color(1, 1, 1, 1f);
        }
        else
        {
            // Dim arrows when not pressing
            if (leftArrow) leftArrow.color = new Color(1, 1, 1, 0.2f);
            if (rightArrow) rightArrow.color = new Color(1, 1, 1, 0.2f);
        }

        // 3. Send data to SandSimulation (Static Variable)
        // We use Lerp so the sand physics changes smoothly, not instantly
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
}