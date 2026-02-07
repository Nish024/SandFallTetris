using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    private List<Vector2Int> lastOccupiedCells = new List<Vector2Int>();

    [Header("References")]
    [SerializeField] private GridManager grid;
    [SerializeField] private TextureGridRenderer textureRenderer;
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private GameObject[] tetrominoPrefabs;
    [SerializeField] private LineDetector lineDetector;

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

        // This existing line in your GameManager handles the smoothness
        activeTetromino.transform.position = Vector3.Lerp(
            activeTetromino.transform.position,
            targetWorldPos,
            Time.deltaTime * horizontalSmoothness
        );

        UpdateGridVisuals();
        textureRenderer.UpdateTexture();
    }

    private void HandleInput()
    {
        if (Input.GetMouseButtonDown(0))
        {
            lastMousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            isFastFalling = false;
        }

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

        // Wall Boundaries from the new Tetromino script
        if (nextPos.x < activeTetromino.leftWallX || nextPos.x > activeTetromino.rightWallX)
            return;

        if (!CheckCollision(nextPos))
        {
            targetWorldPos = nextPos;
        }
    }

    public void SetActiveTetromino(Tetromino newPiece)
    {
        activeTetromino = newPiece;
        targetWorldPos = spawnPoint.position;
        isFastFalling = false;
    }

    private bool CheckCollision(Vector3 worldPos)
    {
        Vector2Int baseGridPos = grid.WorldToGrid(worldPos);

        // Using the pivot-calculated blockOffsets
        foreach (Vector2Int offset in activeTetromino.blockOffsets)
        {
            int centerX = baseGridPos.x + offset.x;
            int centerY = baseGridPos.y + offset.y;

            for (int x = -1; x <= 1; x++)
            {
                for (int y = -1; y <= 1; y++)
                {
                    int targetX = centerX + x;
                    int targetY = centerY + y;

                    if (targetX < 0 || targetX >= grid.Width || targetY < 0) return true;

                    if (grid.GetCell(targetX, targetY) != CellType.Empty &&
                        grid.GetCell(targetX, targetY) != CellType.FallingBlock)
                        return true;
                }
            }
        }
        return false;
    }

    public void RotateActiveTetromino()
    {
        UnityEngine.Debug.Log("--- Attempting Rotation ---");

        Quaternion originalRotation = activeTetromino.pivot.localRotation;
        Vector2Int[] originalOffsets = (Vector2Int[])activeTetromino.blockOffsets.Clone();
        Vector3 originalPos = targetWorldPos;

        activeTetromino.Rotate();

        // NEW LOGIC: Check if we are colliding OR if we are outside the wall boundaries
        if (CheckCollision(targetWorldPos) || IsOutsideWalls(targetWorldPos))
        {
            UnityEngine.Debug.Log("Rotation blocked by wall or sand. Attempting Force Kicks...");

            // Try pushing inward from both sides
            if (TryForceKick(new Vector3(-grid.CellSize, 0, 0))) return;
            if (TryForceKick(new Vector3(-grid.CellSize * 9, 0, 0))) return;
            if (TryForceKick(new Vector3(-grid.CellSize * 10, 0, 0))) return;

            if (TryForceKick(new Vector3(grid.CellSize, 0, 0))) return;
            if (TryForceKick(new Vector3(grid.CellSize * 9, 0, 0))) return;
            if (TryForceKick(new Vector3(grid.CellSize * 10, 0, 0))) return;

            UnityEngine.Debug.LogWarning("All kicks failed. Reverting.");
            activeTetromino.pivot.localRotation = originalRotation;
            activeTetromino.blockOffsets = originalOffsets;
            targetWorldPos = originalPos;
        }
    }

    // Helper function to detect if the piece is physically past the boundary
    private bool IsOutsideWalls(Vector3 pos)
    {
        foreach (Vector2Int offset in activeTetromino.blockOffsets)
        {
            float worldX = pos.x + (offset.x * grid.CellSize);
            if (worldX < activeTetromino.leftWallX || worldX > activeTetromino.rightWallX)
                return true;
        }
        return false;
    }

    private bool TryForceKick(Vector3 shift)
    {
        // 1. Calculate the new test position
        Vector3 testPos = targetWorldPos + shift;

        // 2. TEMPORARILY ignore walls for the math check
        // We only care if we are landing inside actual SAND
        if (!CheckCollision(testPos))
        {
            // 3. HARD CLAMP: Force the position to be within your wall boundaries
            // This ensures the kick never puts you outside the container
            float clampedX = Mathf.Clamp(testPos.x, activeTetromino.leftWallX, activeTetromino.rightWallX);
            targetWorldPos = new Vector3(clampedX, testPos.y, testPos.z);

            // 4. IMPORTANT: Re-sync the Tetromino's grid data to this new world position
            activeTetromino.UpdateGridOffsets();

            UnityEngine.Debug.Log($"SUCCESS: Kick applied to X: {targetWorldPos.x}");
            return true;
        }
        return false;
    }

    private void UpdateGridVisuals()
    {
        foreach (Vector2Int pos in lastOccupiedCells)
        {
            grid.SetCell(pos.x, pos.y, CellType.Empty, new Color32(0, 0, 0, 0));
        }
        lastOccupiedCells.Clear();

        Vector2Int baseGridPos = grid.WorldToGrid(targetWorldPos);

        foreach (Vector2Int offset in activeTetromino.blockOffsets)
        {
            int centerX = baseGridPos.x + offset.x;
            int centerY = baseGridPos.y + offset.y;

            for (int x = -1; x <= 1; x++)
            {
                for (int y = -1; y <= 1; y++)
                {
                    int targetX = centerX + x;
                    int targetY = centerY + y;

                    if (grid.IsInsideGrid(targetX, targetY))
                    {
                        grid.SetCell(targetX, targetY, CellType.FallingBlock, activeTetromino.pieceColor);
                        lastOccupiedCells.Add(new Vector2Int(targetX, targetY));
                    }
                }
            }
        }
    }

    private void LockPiece()
    {
        isFastFalling = false;
        Vector2Int baseGridPos = grid.WorldToGrid(targetWorldPos);

        foreach (Vector2Int offset in activeTetromino.blockOffsets)
        {
            int centerX = baseGridPos.x + offset.x;
            int centerY = baseGridPos.y + offset.y;

            // Convert to sand particles
            for (int x = -2; x <= 2; x++)
            {
                for (int y = -2; y <= 2; y++)
                {
                    if (grid.IsInsideGrid(centerX + x, centerY + y))
                    {
                        grid.SetCell(centerX + x, centerY + y, CellType.Sand, activeTetromino.pieceColor);
                    }
                }
            }
        }

        lastOccupiedCells.Clear();
        StartCoroutine(WaitAndCheckLines(activeTetromino.pieceColor));
        Destroy(activeTetromino.gameObject);
        SpawnRandom();
    }

    private IEnumerator WaitAndCheckLines(Color32 color)
    {
        yield return new WaitForSeconds(0.1f);
        lineDetector.CheckForLines(color);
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