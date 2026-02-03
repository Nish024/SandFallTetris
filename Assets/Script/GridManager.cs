using UnityEngine;

public class GridManager : MonoBehaviour
{
    [Header("Grid Settings")]
    [SerializeField] private int gridWidth = 40;
    [SerializeField] private int gridHeight = 80;
    [SerializeField] private float cellSize = 0.1f;

    [Header("Debug")]
    [SerializeField] private bool drawGizmos = true;

    [SerializeField] private Transform playfield;
    public enum CellType
    {
        Empty,
        Sand,
        Solid
    }

    private CellType[,] grid;
    public int Width => gridWidth;
    public int Height => gridHeight;
    public float CellSize => cellSize;

    private void Awake()
    {
        InitializeGrid();
    }

    #region Grid Initialization
    private void InitializeGrid()
    {
        grid = new CellType[gridWidth, gridHeight];

        for (int x = 0; x < gridWidth; x++)
        {
            for (int y = 0; y < gridHeight; y++)
            {
                grid[x, y] = CellType.Empty;
            }
        }
    }
    #endregion

    #region Grid API (READ / WRITE)
    public bool IsInsideGrid(int x, int y)
    {
        return x >= 0 && x < gridWidth &&
               y >= 0 && y < gridHeight;
    }

    public CellType GetCell(int x, int y)
    {
        if (!IsInsideGrid(x, y))
            return CellType.Solid; // Treat outside as solid wall

        return grid[x, y];
    }

    public void SetCell(int x, int y, CellType type)
    {
        if (!IsInsideGrid(x, y))
            return;

        grid[x, y] = type;
    }

    public bool IsEmpty(int x, int y)
    {
        return GetCell(x, y) == CellType.Empty;
    }
    #endregion

    #region Coordinate Conversion
    public Vector3 GridToWorld(int x, int y)
    {
        Vector3 origin = playfield.position;
        return origin + new Vector3(x * cellSize, y * cellSize, 0f);
    }

    public Vector2Int WorldToGrid(Vector3 worldPos)
    {
        Vector3 localPos = worldPos - transform.position;

        int x = Mathf.FloorToInt(localPos.x / cellSize);
        int y = Mathf.FloorToInt(localPos.y / cellSize);

        return new Vector2Int(x, y);
    }
    #endregion


    private void OnDrawGizmos()
    {
        if (drawGizmos)
        {
            DrawGridLines();
        }
    }

    #region Debug Rendering
    private void DrawGridLines()
    {
        Gizmos.color = new Color(1, 1, 1, 0.1f);

        for (int x = 0; x <= gridWidth; x++)
        {
            Vector3 from = GridToWorld(x, 0);
            Vector3 to = GridToWorld(x, gridHeight);
            Gizmos.DrawLine(from, to);
        }

        for (int y = 0; y <= gridHeight; y++)
        {
            Vector3 from = GridToWorld(0, y);
            Vector3 to = GridToWorld(gridWidth, y);
            Gizmos.DrawLine(from, to);
        }
    }

    private Color GetColor(CellType type)
    {
        return type switch
        {
            CellType.Sand => Color.yellow,
            CellType.Solid => Color.blue,
            _ => Color.clear
        };
    }
    #endregion
}
