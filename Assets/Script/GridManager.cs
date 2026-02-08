using UnityEngine;

public class GridManager : MonoBehaviour
{
    #region Grid Settings
    [Header("Grid Settings")]
    [SerializeField] private int gridWidth = 38;
    [SerializeField] private int gridHeight = 73;
    [SerializeField] private float cellSize = 0.1f;
    [SerializeField] private Transform playfield;

    [Header("Simulation Speed")]
    [Range(0.01f, 0.2f)]
    //[SerializeField] private float sandTickRate = 0.05f; // Lower = Faster, Higher = Slower
    private float timer;
    #endregion

    public Vector3 Origin => playfield != null ? playfield.position : transform.position;
    #region Debug
    [Header("Debug")]
    [SerializeField] private bool drawGizmos = true;
    #endregion

    #region Grid Data
    private CellType[,] grid;
    private bool[,] updatedThisFrame;
    private Color32[] colorData; // Color32 is faster for textures than Color
    #endregion

    #region Public Properties
    public int Width => gridWidth;
    public int Height => gridHeight;
    public float CellSize => cellSize;
    public Color32[] GetColorData() => colorData;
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
        colorData = new Color32[gridWidth * gridHeight]; // Flat array for the texture

        for (int i = 0; i < colorData.Length; i++)
            colorData[i] = new Color32(0, 0, 0, 0); // Transparent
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

    public void SetCell(int x, int y, CellType type, Color32 color)
    {
        if (!IsInsideGrid(x, y)) return;
        grid[x, y] = type;
        // Map 2D (x,y) to 1D index: (y * width) + x
        colorData[y * gridWidth + x] = color;
    }
    public Color32 GetCellColor(int x, int y)
    {
        if (!IsInsideGrid(x, y)) return new Color32(0, 0, 0, 0);
        return colorData[y * gridWidth + x];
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
        // This converts local grid coordinates to rotated world coordinates
        Vector3 localPos = new Vector3(x * CellSize, y * CellSize, 0);
        return transform.TransformPoint(localPos);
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
        // Only draw if we have a valid height/width
        if (Height == 0 || Width == 0) return;

        Gizmos.color = Color.white;

        // Draw Vertical Lines
        for (int x = 0; x <= Width; x++)
        {
            // We use GridToWorld so the lines respect the rotation!
            Vector3 start = GridToWorld(x, 0);
            Vector3 end = GridToWorld(x, Height);
            Gizmos.DrawLine(start, end);
        }

        // Draw Horizontal Lines
        for (int y = 0; y <= Height; y++)
        {
            Vector3 start = GridToWorld(0, y);
            Vector3 end = GridToWorld(Width, y);
            Gizmos.DrawLine(start, end);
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
