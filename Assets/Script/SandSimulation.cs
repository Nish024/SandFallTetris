using UnityEngine;

public class SandSimulation : MonoBehaviour
{
    public GridManager grid;

    // Global variable that TiltController writes to
    public static float TiltBias = 0f;

    [Header("Speed Settings")]
    // Lower number = Faster (0.02f is fast)
    // Higher number = Slower (0.1f is slow)
    public float tickRate = 0.08f;

    private float timer;

    void Update()
    {
        // ACCUMULATE TIME
        timer += Time.deltaTime;

        // ONLY RUN IF ENOUGH TIME HAS PASSED
        if (timer >= tickRate)
        {
            Simulate();
            timer = 0f; // Reset timer
        }
    }

    void Simulate()
    {
        grid.ClearUpdateFlags();

        for (int y = 0; y < grid.Height; y++)
        {
            // Randomize scan direction to prevent bias
            bool scanLeftRight = Random.value > 0.5f;
            int startX = scanLeftRight ? 0 : grid.Width - 1;
            int endX = scanLeftRight ? grid.Width : -1;
            int stepX = scanLeftRight ? 1 : -1;

            for (int x = startX; x != endX; x += stepX)
            {
                if (grid.GetCell(x, y) != CellType.Sand) continue;
                if (grid.WasUpdated(x, y)) continue;

                ApplyPhysics(x, y);
            }
        }
    }

    void ApplyPhysics(int x, int y)
    {
        float bias = TiltBias;
        bool preferLeft = false;
        bool preferRight = false;

        // DETERMINE SLIDE PREFERENCE
        // We reduced the sensitivity slightly so it feels heavier
        if (bias < -0.3f) preferLeft = true;
        else if (bias > 0.3f) preferRight = true;
        else
        {
            preferLeft = Random.value > 0.5f;
            preferRight = !preferLeft;
        }

        // 1. TRY DOWN (Gravity)
        if (grid.IsEmpty(x, y - 1))
        {
            Move(x, y, x, y - 1);
            return;
        }

        // 2. TRY DIAGONAL (Avalanche)
        bool canDownLeft = grid.IsEmpty(x - 1, y - 1);
        bool canDownRight = grid.IsEmpty(x + 1, y - 1);

        if (preferLeft && canDownLeft)
        {
            Move(x, y, x - 1, y - 1);
            return;
        }
        else if (preferRight && canDownRight)
        {
            Move(x, y, x + 1, y - 1);
            return;
        }

        // If preferred direction failed, try the other one
        if (canDownLeft) { Move(x, y, x - 1, y - 1); return; }
        if (canDownRight) { Move(x, y, x + 1, y - 1); return; }

        // 3. SURFACE SLIDE (Sideways)
        // Only slide sideways if the tilt is VERY strong (heavy friction)
        if (Mathf.Abs(bias) > 0.6f)
        {
            bool canSlideLeft = grid.IsEmpty(x - 1, y);
            bool canSlideRight = grid.IsEmpty(x + 1, y);

            if (preferLeft && canSlideLeft) Move(x, y, x - 1, y);
            else if (preferRight && canSlideRight) Move(x, y, x + 1, y);
        }
    }

    void Move(int x1, int y1, int x2, int y2)
    {
        if (!grid.IsInsideGrid(x2, y2)) return;

        Color32 c = grid.GetCellColor(x1, y1);
        grid.SetCell(x2, y2, CellType.Sand, c);
        grid.SetCell(x1, y1, CellType.Empty, new Color32(0, 0, 0, 0));
        grid.MarkUpdated(x2, y2);
    }
}