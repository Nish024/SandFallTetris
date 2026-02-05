using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("References")]
    [SerializeField] private GridManager grid;
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private GameObject[] tetrominoPrefabs;

    [Header("Movement Settings")]
    [SerializeField] private float gravitySpeed = 1.5f;
    [SerializeField] private float fastFallSpeed = 15f;
    [SerializeField] private float horizontalSmoothness = 25f;

    private Tetromino activeTetromino;
    private Vector3 targetWorldPos;
    private Vector2 lastMousePos;
    private bool isFastFalling = false;

    private void Awake() => Instance = this;

    private void Start() => SpawnRandom();

    private void Update()
    {
        if (activeTetromino == null) return;

        HandleInput();
        ApplyGravity();

        // Smooth visual follow
        activeTetromino.transform.position = Vector3.Lerp(
            activeTetromino.transform.position,
            targetWorldPos,
            Time.deltaTime * horizontalSmoothness
        );

        UpdateGridVisuals();
    }

    private void HandleInput()
    {
        // 1. Start Touch/Click
        if (Input.GetMouseButtonDown(0))
        {
            lastMousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            isFastFalling = false;
        }

        // 2. Tap to Rotate / Swipe to Fast Fall
        if (Input.GetMouseButtonUp(0))
        {
            Vector2 releasePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            float dragDistance = Vector2.Distance(lastMousePos, releasePos);

            if (dragDistance < 0.2f)
            {
                RotateActiveTetromino();
            }
            else if (lastMousePos.y - releasePos.y > 1.0f) // Swipe down
            {
                isFastFalling = true;
            }
        }

        // 3. Drag Horizontal
        if (Input.GetMouseButton(0))
        {
            Vector2 currentMousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            float diffX = currentMousePos.x - lastMousePos.x;

            if (Mathf.Abs(diffX) >= grid.CellSize)
            {
                int steps = Mathf.RoundToInt(diffX / grid.CellSize);
                int moveDir = steps > 0 ? 1 : -1;

                for (int i = 0; i < Mathf.Abs(steps); i++)
                {
                    TryMove(new Vector2Int(moveDir, 0));
                }
                lastMousePos.x += steps * grid.CellSize;
            }
        }
    }

    private void ApplyGravity()
    {
        float speed = isFastFalling ? fastFallSpeed : gravitySpeed;
        Vector3 nextPos = targetWorldPos + Vector3.down * speed * Time.deltaTime;

        // Check if we hit something below
        if (CheckCollision(nextPos))
        {
            LockPiece();
        }
        else
        {
            targetWorldPos = nextPos;
        }
    }

    private void TryMove(Vector2Int direction)
    {
        Vector3 nextPos = targetWorldPos + new Vector3(direction.x * grid.CellSize, 0, 0);

        // Prototype Wall Check
        if (nextPos.x < activeTetromino.leftWallX || nextPos.x > activeTetromino.rightWallX)
            return;

        // Grid Check
        if (!CheckCollision(nextPos))
        {
            targetWorldPos = nextPos;
        }
    }
    public void SetActiveTetromino(Tetromino newPiece)
    {
        activeTetromino = newPiece;
        // We snap the target position to the spawn point to start the movement math correctly
        targetWorldPos = spawnPoint.position;
        isFastFalling = false;
    }

    private bool CheckCollision(Vector3 worldPos)
    {
        Vector2Int baseGridPos = grid.WorldToGrid(worldPos);

        foreach (Vector2Int offset in activeTetromino.blockOffsets)
        {
            int x = baseGridPos.x + offset.x;
            int y = baseGridPos.y + offset.y;

            // Bounds & Occupancy
            if (x < 0 || x >= grid.Width || y < 0) return true;
            if (grid.GetCell(x, y) != CellType.Empty && grid.GetCell(x, y) != CellType.FallingBlock)
                return true;
        }
        return false;
    }

    public void RotateActiveTetromino()
    {
        Vector2Int[] originalOffsets = (Vector2Int[])activeTetromino.blockOffsets.Clone();
        activeTetromino.Rotate();

        // Simple Kick: if rotated position is invalid, revert
        if (CheckCollision(targetWorldPos))
        {
            activeTetromino.blockOffsets = originalOffsets;
        }
    }

    private void UpdateGridVisuals()
    {
        ClearFallingCells();
        Vector2Int baseGridPos = grid.WorldToGrid(targetWorldPos);

        foreach (Vector2Int offset in activeTetromino.blockOffsets)
        {
            grid.SetCell(baseGridPos.x + offset.x, baseGridPos.y + offset.y, CellType.FallingBlock);
        }
    }

    private void ClearFallingCells()
    {
        for (int x = 0; x < grid.Width; x++)
            for (int y = 0; y < grid.Height; y++)
                if (grid.GetCell(x, y) == CellType.FallingBlock)
                    grid.SetCell(x, y, CellType.Empty);
    }

    private void LockPiece()
    {
        isFastFalling = false;
        Vector2Int baseGridPos = grid.WorldToGrid(targetWorldPos);

        foreach (Vector2Int offset in activeTetromino.blockOffsets)
        {
            int centerX = baseGridPos.x + offset.x;
            int centerY = baseGridPos.y + offset.y;

            // "BURST" LOGIC: Fill a 4x4 area around each block center
            // This creates 16 sand particles per Tetromino block!
            for (int x = -2; x <= 2; x++)
            {
                for (int y = -2; y <= 2; y++)
                {
                    if (grid.IsInsideGrid(centerX + x, centerY + y))
                    {
                        grid.SetCell(centerX + x, centerY + y, CellType.Sand);
                    }
                }
            }
        }

        Destroy(activeTetromino.gameObject);
        SpawnRandom();
    }

    public void SpawnRandom()
    {
        int index = Random.Range(0, tetrominoPrefabs.Length);
        Vector2Int gridSpawn = grid.WorldToGrid(spawnPoint.position);
        Vector3 snappedSpawn = grid.GridToWorld(gridSpawn.x, gridSpawn.y);

        GameObject go = Instantiate(tetrominoPrefabs[index], snappedSpawn, Quaternion.identity);
        activeTetromino = go.GetComponent<Tetromino>();
        targetWorldPos = snappedSpawn;
    }
}