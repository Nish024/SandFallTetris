using UnityEngine;

public class SandSimulation : MonoBehaviour
{
    #region References
    public GridManager grid;
    #endregion

    #region Settings
    [Header("Simulation Settings")]
    [Range(0f, 1f)]
    [Tooltip("Higher value = Faster spreading (Water-like). Lower value = Steeper piles.")]
    public float spreadChance = 0.3f; // Try 0.3 for steep piles, 0.8 for flat piles
    #endregion

    #region Unity Lifecycle
    void Update()
    {
        Simulate();
    }
    #endregion

    #region Simulation Logic
    void Simulate()
    {
        grid.ClearUpdateFlags();

        // Iterate from Bottom to Top to prevent a pixel from falling through the whole screen in one frame
        for (int y = 0; y < grid.Height; y++)
        {
            for (int x = 0; x < grid.Width; x++)
            {
                if (grid.GetCell(x, y) != CellType.Sand) continue;
                if (grid.WasUpdated(x, y)) continue;

                TryMoveSand(x, y);
            }
        }
    }

    void TryMoveSand(int x, int y)
    {
        // 1. VERTICAL FALL (GRAVITY)
        // We always check this first. If it can fall down, it does so immediately.
        // This ensures falling is fast and responsive.
        if (grid.IsEmpty(x, y - 1))
        {
            Move(x, y, x, y - 1);
            return;
        }

        // 2. FRICTION CHECK (The Pro-Tip!)
        // If we can't fall down, we roll a dice. 
        // If the roll fails, we simply RETURN and do nothing this frame.
        // This keeps the sand stacked in a pile instead of sliding down immediately.
        if (Random.value > spreadChance) return;


        // 3. DIAGONAL SPREAD (SLOWER)
        // If we passed the random check, now we try to slide.
        bool canGoLeft = grid.IsEmpty(x - 1, y - 1);
        bool canGoRight = grid.IsEmpty(x + 1, y - 1);

        if (canGoLeft && canGoRight)
        {
            // Pick a random side so piles don't lean to the left
            if (Random.value > 0.5f) Move(x, y, x - 1, y - 1);
            else Move(x, y, x + 1, y - 1);
        }
        else if (canGoLeft)
        {
            Move(x, y, x - 1, y - 1);
        }
        else if (canGoRight)
        {
            Move(x, y, x + 1, y - 1);
        }
    }

    void Move(int fromX, int fromY, int toX, int toY)
    {
        Color32 cellColor = grid.GetCellColor(fromX, fromY);
        grid.SetCell(toX, toY, CellType.Sand, cellColor);
        grid.SetCell(fromX, fromY, CellType.Empty, new Color32(0, 0, 0, 0));
        grid.MarkUpdated(toX, toY);
    }
    #endregion
}