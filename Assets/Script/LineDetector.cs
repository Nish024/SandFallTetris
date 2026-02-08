using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LineDetector : MonoBehaviour
{
    [SerializeField] private GridManager grid;
    [SerializeField] private TextureGridRenderer textureRenderer;

    public void CheckForLines(Color32 targetColor)
    {
        StartCoroutine(LineDetectionRoutine(targetColor));
    }

    private IEnumerator LineDetectionRoutine(Color32 targetColor)
    {
        // 1. Find ONLY the paths that actually cross from Left to Right
        HashSet<Vector2Int> connectedPath = FindConnectedPath(targetColor);

        if (connectedPath.Count > 0)
        {
            // --- SCORE LOGIC ---
            if (ScoreManager.Instance != null)
            {
                ScoreManager.Instance.AddScoreForClearing(connectedPath.Count);
            }

            // 2. THE SHATTER FLASH (Visuals)
            foreach (Vector2Int pos in connectedPath)
            {
                float chance = Random.value;
                if (chance < 0.5f)
                    grid.SetCell(pos.x, pos.y, CellType.StaticFlash, new Color32(255, 255, 255, 255));
                else
                    grid.SetCell(pos.x, pos.y, CellType.Empty, new Color32(0, 0, 0, 0));
            }
            textureRenderer.UpdateTexture();

            yield return new WaitForSeconds(0.1f);

            // 3. FINAL CLEAR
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
        HashSet<Vector2Int> pixelsToClear = new HashSet<Vector2Int>();
        HashSet<Vector2Int> globalVisited = new HashSet<Vector2Int>();

        // We only start searching from the LEFT WALL (x=0 and x=1)
        for (int x = 0; x <= 1; x++)
        {
            for (int y = 0; y < grid.Height; y++)
            {
                Vector2Int startPos = new Vector2Int(x, y);

                // If this pixel matches color AND hasn't been part of a previous blob check
                if (grid.IsInsideGrid(x, y) &&
                    !globalVisited.Contains(startPos) &&
                    ColorsMatch(grid.GetCellColor(x, y), target))
                {
                    // Analyze this specific disconnected "island"
                    var result = AnalyzeIsland(startPos, target, globalVisited);

                    // Only clear this island if IT specifically reached the right side
                    if (result.reachedRight)
                    {
                        pixelsToClear.UnionWith(result.islandPixels);
                    }
                }
            }
        }

        return pixelsToClear;
    }

    // Helper function to Flood Fill a single blob
    private (HashSet<Vector2Int> islandPixels, bool reachedRight) AnalyzeIsland(Vector2Int start, Color32 target, HashSet<Vector2Int> globalVisited)
    {
        HashSet<Vector2Int> island = new HashSet<Vector2Int>();
        Queue<Vector2Int> queue = new Queue<Vector2Int>();
        bool reachedRight = false;

        queue.Enqueue(start);
        globalVisited.Add(start); // Mark globally so we don't process this blob again
        island.Add(start);

        while (queue.Count > 0)
        {
            Vector2Int current = queue.Dequeue();

            // WIN CONDITION: Did this blob touch the Right Wall?
            if (current.x >= grid.Width - 2) reachedRight = true;

            // 8-Way Search
            for (int dx = -1; dx <= 1; dx++)
            {
                for (int dy = -1; dy <= 1; dy++)
                {
                    if (dx == 0 && dy == 0) continue;

                    Vector2Int nb = new Vector2Int(current.x + dx, current.y + dy);

                    if (grid.IsInsideGrid(nb.x, nb.y) && !globalVisited.Contains(nb))
                    {
                        if (ColorsMatch(grid.GetCellColor(nb.x, nb.y), target))
                        {
                            globalVisited.Add(nb); // Mark globally
                            island.Add(nb);        // Add to local island
                            queue.Enqueue(nb);
                        }
                    }
                }
            }
        }

        return (island, reachedRight);
    }

    private bool ColorsMatch(Color32 a, Color32 b)
    {
        if (a.a == 0 || b.a == 0) return false;
        return Mathf.Abs(a.r - b.r) < 5 &&
               Mathf.Abs(a.g - b.g) < 5 &&
               Mathf.Abs(a.b - b.b) < 5;
    }
}