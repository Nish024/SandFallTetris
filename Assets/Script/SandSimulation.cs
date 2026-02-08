using UnityEngine;

public class SandSimulation : MonoBehaviour
{
    public GridManager grid;

    [Header("Simulation Settings")]
    [Range(0f, 1f)]
    public float spreadChance = 0.3f;

    public static float TiltBias = 0f;

    void Update()
    {
        Simulate();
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

                TryMoveSand(x, y);
            }
        }
    }

    void TryMoveSand(int x, int y)
    {
        // 1. GRAVITY (Down)
        if (grid.IsEmpty(x, y - 1))
        {
            Move(x, y, x, y - 1);
            return;
        }

        // 2. TILT BIAS CALCULATION
        // If TiltBias is -0.5 (Left), we force a slide to the left.
        float bias = TiltBias;

        // Make it slippery! If tilted, ignore friction almost entirely.
        float currentSpread = (Mathf.Abs(bias) > 0.1f) ? 0.95f : spreadChance;

        if (Random.value > currentSpread) return;

        // 3. DETERMINE SLIDE DIRECTION
        // If Bias is Negative (Left), tryLeftFirst becomes ALWAYS true
        bool tryLeftFirst = (bias < -0.1f) ? true :
                            (bias > 0.1f) ? false :
                            (Random.value > 0.5f);

        bool canGoLeft = grid.IsEmpty(x - 1, y - 1);
        bool canGoRight = grid.IsEmpty(x + 1, y - 1);

        if (tryLeftFirst)
        {
            if (canGoLeft) Move(x, y, x - 1, y - 1);
            else if (canGoRight) Move(x, y, x + 1, y - 1); // Fallback
        }
        else
        {
            if (canGoRight) Move(x, y, x + 1, y - 1);
            else if (canGoLeft) Move(x, y, x - 1, y - 1); // Fallback
        }
    }

    void Move(int fromX, int fromY, int toX, int toY)
    {
        Color32 cellColor = grid.GetCellColor(fromX, fromY);
        grid.SetCell(toX, toY, CellType.Sand, cellColor);
        grid.SetCell(fromX, fromY, CellType.Empty, new Color32(0, 0, 0, 0));
        grid.MarkUpdated(toX, toY);
    }
}