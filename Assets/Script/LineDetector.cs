using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LineDetector : MonoBehaviour
{
    [SerializeField] private GridManager grid;
    [SerializeField] private TextureGridRenderer textureRenderer;

    // This is called from GameManager.LockPiece()
    public void CheckForLines(Color32 targetColor)
    {
        StartCoroutine(LineDetectionRoutine(targetColor));
    }

    private IEnumerator LineDetectionRoutine(Color32 targetColor)
    {
        HashSet<Vector2Int> connectedPath = FindConnectedPath(targetColor);

        if (connectedPath.Count > 0)
        {
            // --- NEW: ADD SCORE HERE ---
            // We verify ScoreManager exists to prevent crashes if you forget to add it to the scene
            if (ScoreManager.Instance != null)
            {
                ScoreManager.Instance.AddScoreForClearing(connectedPath.Count);
            }
            // ---------------------------

            // 1. THE SHATTER FLASH: Randomly decide pixel fate
            foreach (Vector2Int pos in connectedPath)
            {
                float chance = Random.value;
                if (chance < 0.5f)
                {
                    grid.SetCell(pos.x, pos.y, CellType.StaticFlash, new Color32(255, 255, 255, 255));
                }
                else
                {
                    grid.SetCell(pos.x, pos.y, CellType.Empty, new Color32(0, 0, 0, 0));
                }
            }
            textureRenderer.UpdateTexture();

            yield return new WaitForSeconds(0.1f);

            // 2. THE FINAL CLEAR
            foreach (Vector2Int pos in connectedPath)
            {
                grid.SetCell(pos.x, pos.y, CellType.Empty, new Color32(0, 0, 0, 0));
                grid.MarkUpdated(pos.x, pos.y);
            }

            textureRenderer.UpdateTexture();
        }
    }

    private HashSet<Vector2Int> FindConnectedPath(Color32 target)
    {
        HashSet<Vector2Int> visited = new HashSet<Vector2Int>();
        Queue<Vector2Int> queue = new Queue<Vector2Int>();
        List<Vector2Int> allConnected = new List<Vector2Int>();

        // 1. START ZONE: Check the first 2 columns (x=0 and x=1)
        // This handles cases where sand is 1 pixel away from the absolute edge
        for (int x = 0; x <= 1; x++)
        {
            for (int y = 0; y < grid.Height; y++)
            {
                if (ColorsMatch(grid.GetCellColor(x, y), target))
                {
                    Vector2Int start = new Vector2Int(x, y);
                    if (!visited.Contains(start))
                    {
                        queue.Enqueue(start);
                        visited.Add(start);
                    }
                }
            }
        }

        bool reachedRight = false;
        while (queue.Count > 0)
        {
            Vector2Int current = queue.Dequeue();
            allConnected.Add(current);

            // 2. WIN CONDITION: Check if we are within 2 pixels of the right wall
            if (current.x >= grid.Width - 2) reachedRight = true;

            // 3. 8-WAY SEARCH: Include diagonals so thin lines don't break
            for (int dx = -1; dx <= 1; dx++)
            {
                for (int dy = -1; dy <= 1; dy++)
                {
                    if (dx == 0 && dy == 0) continue;

                    Vector2Int nb = new Vector2Int(current.x + dx, current.y + dy);
                    if (grid.IsInsideGrid(nb.x, nb.y) && !visited.Contains(nb))
                    {
                        if (ColorsMatch(grid.GetCellColor(nb.x, nb.y), target))
                        {
                            visited.Add(nb);
                            queue.Enqueue(nb);
                        }
                    }
                }
            }
        }
        return reachedRight ? new HashSet<Vector2Int>(allConnected) : new HashSet<Vector2Int>();
    }

    private bool ColorsMatch(Color32 a, Color32 b)
    {
        // If it's transparent, it's definitely not a match
        if (a.a == 0 || b.a == 0) return false;

        // Check if the colors are almost identical
        return Mathf.Abs(a.r - b.r) < 5 &&
               Mathf.Abs(a.g - b.g) < 5 &&
               Mathf.Abs(a.b - b.b) < 5;
    }
}