using UnityEngine;

public class SandSimulation : MonoBehaviour
{
    public GridManager grid;
    public TextureGridRenderer textureRenderer;

    public static float TiltBias = 0f;

    [Header("Speed Settings")]
    public float tickRate = 0.08f;

    private float timer;

    private void Update()
    {
        timer += Time.deltaTime;

        if (timer >= tickRate)
        {
            Simulate();
            timer = 0f;
        }
    }

    private void Simulate()
    {
        grid.ClearUpdateFlags();
        bool hasMoved = false;

        for (int y = 0; y < grid.Height; y++)
        {
            bool scanLeftRight = Random.value > 0.5f;
            int startX = scanLeftRight ? 0 : grid.Width - 1;
            int endX = scanLeftRight ? grid.Width : -1;
            int stepX = scanLeftRight ? 1 : -1;

            for (int x = startX; x != endX; x += stepX)
            {
                if (grid.GetCell(x, y) != CellType.Sand) continue;
                if (grid.WasUpdated(x, y)) continue;

                if (ApplyPhysics(x, y))
                    hasMoved = true;
            }
        }

        // Only redraw when something changed
        if (hasMoved && textureRenderer != null)
            textureRenderer.UpdateTexture();
    }

    private bool ApplyPhysics(int x, int y)
    {
        float bias = TiltBias;
        bool preferLeft = false;
        bool preferRight = false;

        if (bias < -0.3f) preferLeft = true;
        else if (bias > 0.3f) preferRight = true;
        else
        {
            preferLeft = Random.value > 0.5f;
            preferRight = !preferLeft;
        }

        // Down
        if (grid.IsEmpty(x, y - 1))
        {
            Move(x, y, x, y - 1);
            return true;
        }

        // Diagonal
        bool canDownLeft = grid.IsEmpty(x - 1, y - 1);
        bool canDownRight = grid.IsEmpty(x + 1, y - 1);

        if (preferLeft && canDownLeft) { Move(x, y, x - 1, y - 1); return true; }
        if (preferRight && canDownRight) { Move(x, y, x + 1, y - 1); return true; }

        if (canDownLeft) { Move(x, y, x - 1, y - 1); return true; }
        if (canDownRight) { Move(x, y, x + 1, y - 1); return true; }

        // Side slide when strongly tilted
        if (Mathf.Abs(bias) > 0.6f)
        {
            bool canSlideLeft = grid.IsEmpty(x - 1, y);
            bool canSlideRight = grid.IsEmpty(x + 1, y);

            if (preferLeft && canSlideLeft) { Move(x, y, x - 1, y); return true; }
            if (preferRight && canSlideRight) { Move(x, y, x + 1, y); return true; }
        }

        return false;
    }

    private void Move(int x1, int y1, int x2, int y2)
    {
        if (!grid.IsInsideGrid(x2, y2)) return;

        Color32 c = grid.GetCellColor(x1, y1);
        grid.SetCell(x2, y2, CellType.Sand, c);
        grid.SetCell(x1, y1, CellType.Empty, new Color32(0, 0, 0, 0));
        grid.MarkUpdated(x2, y2);
    }
}