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
        HashSet<Vector2Int> connectedPath = FindConnectedPath(targetColor);

        if (connectedPath.Count > 0)
        {
            if (ScoreManager.Instance != null)
                ScoreManager.Instance.AddScoreForClearing(connectedPath.Count);

            // Flash effect
            foreach (Vector2Int pos in connectedPath)
            {
                if (Random.value < 0.5f)
                    grid.SetCell(pos.x, pos.y, CellType.StaticFlash, new Color32(255, 255, 255, 255));
                else
                    grid.SetCell(pos.x, pos.y, CellType.Empty, new Color32(0, 0, 0, 0));
            }
            textureRenderer.UpdateTexture();

            yield return new WaitForSeconds(0.1f);

            // Final clear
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

        for (int x = 0; x <= 1; x++)
        {
            for (int y = 0; y < grid.Height; y++)
            {
                Vector2Int startPos = new Vector2Int(x, y);

                if (grid.IsInsideGrid(x, y) &&
                    !globalVisited.Contains(startPos) &&
                    ColorsMatch(grid.GetCellColor(x, y), target))
                {
                    var result = AnalyzeIsland(startPos, target, globalVisited);

                    if (result.reachedRight)
                        pixelsToClear.UnionWith(result.islandPixels);
                }
            }
        }

        return pixelsToClear;
    }

    private (HashSet<Vector2Int> islandPixels, bool reachedRight) AnalyzeIsland(Vector2Int start, Color32 target, HashSet<Vector2Int> globalVisited)
    {
        HashSet<Vector2Int> island = new HashSet<Vector2Int>();
        Queue<Vector2Int> queue = new Queue<Vector2Int>();
        bool reachedRight = false;

        queue.Enqueue(start);
        globalVisited.Add(start);
        island.Add(start);

        while (queue.Count > 0)
        {
            Vector2Int current = queue.Dequeue();

            if (current.x >= grid.Width - 2)
                reachedRight = true;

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
                            globalVisited.Add(nb);
                            island.Add(nb);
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