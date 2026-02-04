using UnityEngine;

public class GridManager : MonoBehaviour
{
    #region Grid Settings
    [Header("Grid Settings")]
    [SerializeField] private int gridWidth = 40;
    [SerializeField] private int gridHeight = 80;
    [SerializeField] private float cellSize = 0.1f;
    [SerializeField] private Transform playfield;
    #endregion

    public Vector3 Origin => playfield != null ? playfield.position : transform.position;
    #region Debug
    [Header("Debug")]
    [SerializeField] private bool drawGizmos = true;
    #endregion

    #region Grid Data
    private CellType[,] grid;
    private bool[,] updatedThisFrame;
    #endregion

    #region Public Properties
    public int Width => gridWidth;
    public int Height => gridHeight;
    public float CellSize => cellSize;
    #endregion

    #region Unity Lifecycle
    private void Awake()
    {
        InitializeGrid();
        InitializeSimulationBuffer();
    }
    #endregion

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

    private void InitializeSimulationBuffer()
    {
        updatedThisFrame = new bool[gridWidth, gridHeight];
    }
    #endregion

    #region Grid API (Read / Write)
    public bool IsInsideGrid(int x, int y)
    {
        return x >= 0 && x < gridWidth &&
               y >= 0 && y < gridHeight;
    }

    public CellType GetCell(int x, int y)
    {
        if (!IsInsideGrid(x, y))
            return CellType.Solid; // Outside = wall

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

    public void MoveCell(int fromX, int fromY, int toX, int toY)
    {
        if (!IsInsideGrid(toX, toY))
            return;

        grid[toX, toY] = grid[fromX, fromY];
        grid[fromX, fromY] = CellType.Empty;

        MarkUpdated(toX, toY);
    }
    #endregion

    #region Simulation Helpers
    public void ClearUpdateFlags()
    {
        System.Array.Clear(updatedThisFrame, 0, updatedThisFrame.Length);
    }

    public bool WasUpdated(int x, int y)
    {
        return IsInsideGrid(x, y) && updatedThisFrame[x, y];
    }

    public void MarkUpdated(int x, int y)
    {
        if (IsInsideGrid(x, y))
            updatedThisFrame[x, y] = true;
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
        Vector3 localPos = worldPos - playfield.position;

        int x = Mathf.FloorToInt(localPos.x / cellSize);
        int y = Mathf.FloorToInt(localPos.y / cellSize);

        return new Vector2Int(x, y);
    }
    #endregion

    #region Debug Rendering
    private void OnDrawGizmos()
    {
        if (!drawGizmos || grid == null || playfield == null)
            return;

        DrawGridLines();
        DrawCells();
    }

    private void DrawGridLines()
    {
        Gizmos.color = new Color(1f, 1f, 1f, 0.1f);

        for (int x = 0; x <= gridWidth; x++)
        {
            Gizmos.DrawLine(
                GridToWorld(x, 0),
                GridToWorld(x, gridHeight)
            );
        }

        for (int y = 0; y <= gridHeight; y++)
        {
            Gizmos.DrawLine(
                GridToWorld(0, y),
                GridToWorld(gridWidth, y)
            );
        }
    }

    private void DrawCells()
    {
        for (int x = 0; x < gridWidth; x++)
        {
            for (int y = 0; y < gridHeight; y++)
            {
                if (grid[x, y] == CellType.Empty)
                    continue;

                Gizmos.color = GetColor(grid[x, y]);
                Gizmos.DrawCube(
                    GridToWorld(x, y),
                    Vector3.one * (cellSize * 0.9f)
                );
            }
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
