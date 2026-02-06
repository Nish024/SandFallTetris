using UnityEngine;

public class SandSimulation : MonoBehaviour
{
    #region References
    public GridManager grid;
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
        if (grid.IsEmpty(x, y - 1))
        {
            Move(x, y, x, y - 1);
            return;
        }

        if (grid.IsEmpty(x - 1, y - 1))
        {
            Move(x, y, x - 1, y - 1);
            return;
        }

        if (grid.IsEmpty(x + 1, y - 1))
        {
            Move(x, y, x + 1, y - 1);
        }
    }

    void Move(int fromX, int fromY, int toX, int toY)
    {
        // 1. Get the color of the sand before moving it
        Color32 cellColor = grid.GetCellColor(fromX, fromY);

        // 2. Set the new cell to Sand with that color
        grid.SetCell(toX, toY, CellType.Sand, cellColor);

        // 3. Set the old cell to Empty with a transparent color
        grid.SetCell(fromX, fromY, CellType.Empty, new Color32(0, 0, 0, 0));

        // 4. Mark as updated for the simulation logic
        grid.MarkUpdated(toX, toY);
    }
    #endregion
}
